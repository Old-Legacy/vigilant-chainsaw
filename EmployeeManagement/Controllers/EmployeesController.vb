Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports EmployeeManagement.Data
Imports EmployeeManagement.Models

Namespace Controllers
    <ApiController>
    <Route("api/[controller]")>
    Public Class EmployeesController
        Inherits ControllerBase

        Private ReadOnly _context As EmployeeDbContext

        Public Sub New(context As EmployeeDbContext)
            _context = context
        End Sub

        ' GET: api/Employees
        <HttpGet>
        Public Async Function GetEmployees() As Task(Of ActionResult(Of IEnumerable(Of Employee)))
            Dim employees = Await _context.Employees _
                .Include(Function(e) e.Notes) _
                .Include(Function(e) e.Documents) _
                .ToListAsync()
            Return Ok(employees)
        End Function

        ' GET: api/Employees/5
        <HttpGet("{id}")>
        Public Async Function GetEmployee(id As Integer) As Task(Of ActionResult(Of Employee))
            Dim employee = Await _context.Employees _
                .Include(Function(e) e.Notes) _
                .Include(Function(e) e.Documents) _
                .FirstOrDefaultAsync(Function(e) e.Id = id)

            If employee Is Nothing Then
                Return NotFound()
            End If

            Return Ok(employee)
        End Function

        ' POST: api/Employees
        <HttpPost>
        Public Async Function CreateEmployee(employee As Employee) As Task(Of ActionResult(Of Employee))
            employee.CreatedAt = DateTime.UtcNow
            employee.UpdatedAt = DateTime.UtcNow

            _context.Employees.Add(employee)
            Await _context.SaveChangesAsync()

            Return CreatedAtAction(NameOf(GetEmployee), New With {.id = employee.Id}, employee)
        End Function

        ' PUT: api/Employees/5
        <HttpPut("{id}")>
        Public Async Function UpdateEmployee(id As Integer, employee As Employee) As Task(Of IActionResult)
            If id <> employee.Id Then
                Return BadRequest()
            End If

            Dim existingEmployee = Await _context.Employees.FindAsync(id)
            If existingEmployee Is Nothing Then
                Return NotFound()
            End If

            existingEmployee.FirstName = employee.FirstName
            existingEmployee.LastName = employee.LastName
            existingEmployee.Email = employee.Email
            existingEmployee.Department = employee.Department
            existingEmployee.JobTitle = employee.JobTitle
            existingEmployee.HireDate = employee.HireDate
            existingEmployee.Salary = employee.Salary
            existingEmployee.IsActive = employee.IsActive
            existingEmployee.UpdatedAt = DateTime.UtcNow

            Try
                Await _context.SaveChangesAsync()
            Catch ex As DbUpdateConcurrencyException
                If Not EmployeeExists(id) Then
                    Return NotFound()
                Else
                    Throw
                End If
            End Try

            Return NoContent()
        End Function

        ' DELETE: api/Employees/5
        <HttpDelete("{id}")>
        Public Async Function DeleteEmployee(id As Integer) As Task(Of IActionResult)
            Dim employee = Await _context.Employees.FindAsync(id)
            If employee Is Nothing Then
                Return NotFound()
            End If

            _context.Employees.Remove(employee)
            Await _context.SaveChangesAsync()

            Return NoContent()
        End Function

        Private Function EmployeeExists(id As Integer) As Boolean
            Return _context.Employees.Any(Function(e) e.Id = id)
        End Function
    End Class
End Namespace
