Imports System.IO
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.AspNetCore.Hosting
Imports Microsoft.AspNetCore.Http
Imports Microsoft.EntityFrameworkCore
Imports EmployeeManagement.Data
Imports EmployeeManagement.Models

Namespace Controllers
    <ApiController>
    <Route("api/employees/{employeeId}/[controller]")>
    Public Class DocumentsController
        Inherits ControllerBase

        Private ReadOnly _context As EmployeeDbContext
        Private ReadOnly _uploadPath As String

        Public Sub New(context As EmployeeDbContext, env As IWebHostEnvironment)
            _context = context
            _uploadPath = IO.Path.Combine(env.ContentRootPath, "uploads")
            If Not IO.Directory.Exists(_uploadPath) Then
                IO.Directory.CreateDirectory(_uploadPath)
            End If
        End Sub

        ' GET: api/employees/5/documents
        <HttpGet>
        Public Async Function GetDocuments(employeeId As Integer) As Task(Of ActionResult(Of IEnumerable(Of EmployeeDocument)))
            Dim employeeExists = Await _context.Employees.AnyAsync(Function(e) e.Id = employeeId)
            If Not employeeExists Then
                Return NotFound("Employee not found")
            End If

            Dim documents = Await _context.EmployeeDocuments _
                .Where(Function(d) d.EmployeeId = employeeId) _
                .OrderByDescending(Function(d) d.UploadedAt) _
                .ToListAsync()
            Return Ok(documents)
        End Function

        ' GET: api/employees/5/documents/1
        <HttpGet("{id}")>
        Public Async Function GetDocument(employeeId As Integer, id As Integer) As Task(Of ActionResult(Of EmployeeDocument))
            Dim document = Await _context.EmployeeDocuments _
                .FirstOrDefaultAsync(Function(d) d.Id = id AndAlso d.EmployeeId = employeeId)

            If document Is Nothing Then
                Return NotFound()
            End If

            Return Ok(document)
        End Function

        ' GET: api/employees/5/documents/1/download
        <HttpGet("{id}/download")>
        Public Async Function DownloadDocument(employeeId As Integer, id As Integer) As Task(Of IActionResult)
            Dim document = Await _context.EmployeeDocuments _
                .FirstOrDefaultAsync(Function(d) d.Id = id AndAlso d.EmployeeId = employeeId)

            If document Is Nothing Then
                Return NotFound()
            End If

            Dim filePath = IO.Path.Combine(_uploadPath, document.FileName)
            If Not IO.File.Exists(filePath) Then
                Return NotFound("File not found on disk")
            End If

            Dim fileBytes = Await IO.File.ReadAllBytesAsync(filePath)
            Return File(fileBytes, document.ContentType, document.OriginalFileName)
        End Function

        ' POST: api/employees/5/documents
        <HttpPost>
        Public Async Function UploadDocument(employeeId As Integer, file As IFormFile, <FromForm> description As String) As Task(Of ActionResult(Of EmployeeDocument))
            Dim employeeExists = Await _context.Employees.AnyAsync(Function(e) e.Id = employeeId)
            If Not employeeExists Then
                Return NotFound("Employee not found")
            End If

            If file Is Nothing OrElse file.Length = 0 Then
                Return BadRequest("No file uploaded")
            End If

            ' Generate unique filename
            Dim uniqueFileName = $"{Guid.NewGuid()}{IO.Path.GetExtension(file.FileName)}"
            Dim filePath = IO.Path.Combine(_uploadPath, uniqueFileName)

            ' Save file to disk
            Using stream As New IO.FileStream(filePath, IO.FileMode.Create)
                Await file.CopyToAsync(stream)
            End Using

            ' Create document record
            Dim document As New EmployeeDocument() With {
                .EmployeeId = employeeId,
                .FileName = uniqueFileName,
                .OriginalFileName = file.FileName,
                .ContentType = file.ContentType,
                .FileSize = file.Length,
                .Description = If(description, ""),
                .UploadedAt = DateTime.UtcNow
            }

            _context.EmployeeDocuments.Add(document)
            Await _context.SaveChangesAsync()

            Return CreatedAtAction(NameOf(GetDocument), New With {.employeeId = employeeId, .id = document.Id}, document)
        End Function

        ' DELETE: api/employees/5/documents/1
        <HttpDelete("{id}")>
        Public Async Function DeleteDocument(employeeId As Integer, id As Integer) As Task(Of IActionResult)
            Dim document = Await _context.EmployeeDocuments _
                .FirstOrDefaultAsync(Function(d) d.Id = id AndAlso d.EmployeeId = employeeId)

            If document Is Nothing Then
                Return NotFound()
            End If

            ' Delete file from disk
            Dim filePath = IO.Path.Combine(_uploadPath, document.FileName)
            If IO.File.Exists(filePath) Then
                IO.File.Delete(filePath)
            End If

            _context.EmployeeDocuments.Remove(document)
            Await _context.SaveChangesAsync()

            Return NoContent()
        End Function
    End Class
End Namespace
