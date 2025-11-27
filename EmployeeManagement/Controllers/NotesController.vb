Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports EmployeeManagement.Data
Imports EmployeeManagement.Models

Namespace Controllers
    <ApiController>
    <Route("api/employees/{employeeId}/[controller]")>
    Public Class NotesController
        Inherits ControllerBase

        Private ReadOnly _context As EmployeeDbContext

        Public Sub New(context As EmployeeDbContext)
            _context = context
        End Sub

        ' GET: api/employees/5/notes
        <HttpGet>
        Public Async Function GetNotes(employeeId As Integer) As Task(Of ActionResult(Of IEnumerable(Of EmployeeNote)))
            Dim employeeExists = Await _context.Employees.AnyAsync(Function(e) e.Id = employeeId)
            If Not employeeExists Then
                Return NotFound("Employee not found")
            End If

            Dim notes = Await _context.EmployeeNotes _
                .Where(Function(n) n.EmployeeId = employeeId) _
                .OrderByDescending(Function(n) n.CreatedAt) _
                .ToListAsync()
            Return Ok(notes)
        End Function

        ' GET: api/employees/5/notes/1
        <HttpGet("{id}")>
        Public Async Function GetNote(employeeId As Integer, id As Integer) As Task(Of ActionResult(Of EmployeeNote))
            Dim note = Await _context.EmployeeNotes _
                .FirstOrDefaultAsync(Function(n) n.Id = id AndAlso n.EmployeeId = employeeId)

            If note Is Nothing Then
                Return NotFound()
            End If

            Return Ok(note)
        End Function

        ' POST: api/employees/5/notes
        <HttpPost>
        Public Async Function CreateNote(employeeId As Integer, note As EmployeeNote) As Task(Of ActionResult(Of EmployeeNote))
            Dim employeeExists = Await _context.Employees.AnyAsync(Function(e) e.Id = employeeId)
            If Not employeeExists Then
                Return NotFound("Employee not found")
            End If

            note.EmployeeId = employeeId
            note.CreatedAt = DateTime.UtcNow
            note.UpdatedAt = DateTime.UtcNow

            _context.EmployeeNotes.Add(note)
            Await _context.SaveChangesAsync()

            Return CreatedAtAction(NameOf(GetNote), New With {.employeeId = employeeId, .id = note.Id}, note)
        End Function

        ' PUT: api/employees/5/notes/1
        <HttpPut("{id}")>
        Public Async Function UpdateNote(employeeId As Integer, id As Integer, note As EmployeeNote) As Task(Of IActionResult)
            If id <> note.Id Then
                Return BadRequest()
            End If

            Dim existingNote = Await _context.EmployeeNotes _
                .FirstOrDefaultAsync(Function(n) n.Id = id AndAlso n.EmployeeId = employeeId)

            If existingNote Is Nothing Then
                Return NotFound()
            End If

            existingNote.Title = note.Title
            existingNote.Content = note.Content
            existingNote.UpdatedAt = DateTime.UtcNow

            Await _context.SaveChangesAsync()

            Return NoContent()
        End Function

        ' DELETE: api/employees/5/notes/1
        <HttpDelete("{id}")>
        Public Async Function DeleteNote(employeeId As Integer, id As Integer) As Task(Of IActionResult)
            Dim note = Await _context.EmployeeNotes _
                .FirstOrDefaultAsync(Function(n) n.Id = id AndAlso n.EmployeeId = employeeId)

            If note Is Nothing Then
                Return NotFound()
            End If

            _context.EmployeeNotes.Remove(note)
            Await _context.SaveChangesAsync()

            Return NoContent()
        End Function
    End Class
End Namespace
