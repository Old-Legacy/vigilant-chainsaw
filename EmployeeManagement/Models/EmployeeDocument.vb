Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Namespace Models
    Public Class EmployeeDocument
        <Key>
        Public Property Id As Integer

        <Required>
        Public Property EmployeeId As Integer

        <Required>
        <StringLength(255)>
        Public Property FileName As String

        <Required>
        <StringLength(255)>
        Public Property OriginalFileName As String

        <StringLength(100)>
        Public Property ContentType As String

        Public Property FileSize As Long

        <StringLength(500)>
        Public Property Description As String

        Public Property UploadedAt As DateTime = DateTime.UtcNow

        ' Navigation property
        <ForeignKey("EmployeeId")>
        Public Overridable Property Employee As Employee
    End Class
End Namespace
