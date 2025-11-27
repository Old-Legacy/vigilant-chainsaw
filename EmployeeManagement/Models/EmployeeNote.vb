Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Namespace Models
    Public Class EmployeeNote
        <Key>
        Public Property Id As Integer

        <Required>
        Public Property EmployeeId As Integer

        <Required>
        <StringLength(500)>
        Public Property Title As String

        <Required>
        Public Property Content As String

        Public Property CreatedAt As DateTime = DateTime.UtcNow

        Public Property UpdatedAt As DateTime = DateTime.UtcNow

        ' Navigation property
        <ForeignKey("EmployeeId")>
        Public Overridable Property Employee As Employee
    End Class
End Namespace
