Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class Employee
        <Key>
        Public Property Id As Integer

        <Required>
        <StringLength(100)>
        Public Property FirstName As String

        <Required>
        <StringLength(100)>
        Public Property LastName As String

        <Required>
        <EmailAddress>
        <StringLength(255)>
        Public Property Email As String

        <StringLength(100)>
        Public Property Department As String

        <StringLength(100)>
        Public Property JobTitle As String

        Public Property HireDate As DateTime

        Public Property Salary As Decimal

        Public Property IsActive As Boolean = True

        Public Property CreatedAt As DateTime = DateTime.UtcNow

        Public Property UpdatedAt As DateTime = DateTime.UtcNow

        ' Navigation properties
        Public Overridable Property Notes As ICollection(Of EmployeeNote) = New List(Of EmployeeNote)()
        Public Overridable Property Documents As ICollection(Of EmployeeDocument) = New List(Of EmployeeDocument)()
    End Class
End Namespace
