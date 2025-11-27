Imports Microsoft.EntityFrameworkCore
Imports EmployeeManagement.Models

Namespace Data
    Public Class EmployeeDbContext
        Inherits DbContext

        Public Sub New(options As DbContextOptions(Of EmployeeDbContext))
            MyBase.New(options)
        End Sub

        Public Property Employees As DbSet(Of Employee)
        Public Property EmployeeNotes As DbSet(Of EmployeeNote)
        Public Property EmployeeDocuments As DbSet(Of EmployeeDocument)

        Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
            MyBase.OnModelCreating(modelBuilder)

            ' Configure Employee entity
            modelBuilder.Entity(Of Employee)() _
                .HasMany(Function(e) e.Notes) _
                .WithOne(Function(n) n.Employee) _
                .HasForeignKey(Function(n) n.EmployeeId) _
                .OnDelete(DeleteBehavior.Cascade)

            modelBuilder.Entity(Of Employee)() _
                .HasMany(Function(e) e.Documents) _
                .WithOne(Function(d) d.Employee) _
                .HasForeignKey(Function(d) d.EmployeeId) _
                .OnDelete(DeleteBehavior.Cascade)

            ' Seed some sample data
            modelBuilder.Entity(Of Employee)().HasData(
                New Employee() With {
                    .Id = 1,
                    .FirstName = "John",
                    .LastName = "Doe",
                    .Email = "john.doe@example.com",
                    .Department = "Engineering",
                    .JobTitle = "Senior Developer",
                    .HireDate = New DateTime(2020, 1, 15),
                    .Salary = 85000D,
                    .IsActive = True,
                    .CreatedAt = DateTime.UtcNow,
                    .UpdatedAt = DateTime.UtcNow
                },
                New Employee() With {
                    .Id = 2,
                    .FirstName = "Jane",
                    .LastName = "Smith",
                    .Email = "jane.smith@example.com",
                    .Department = "Marketing",
                    .JobTitle = "Marketing Manager",
                    .HireDate = New DateTime(2019, 6, 1),
                    .Salary = 75000D,
                    .IsActive = True,
                    .CreatedAt = DateTime.UtcNow,
                    .UpdatedAt = DateTime.UtcNow
                },
                New Employee() With {
                    .Id = 3,
                    .FirstName = "Bob",
                    .LastName = "Johnson",
                    .Email = "bob.johnson@example.com",
                    .Department = "Human Resources",
                    .JobTitle = "HR Specialist",
                    .HireDate = New DateTime(2021, 3, 10),
                    .Salary = 65000D,
                    .IsActive = True,
                    .CreatedAt = DateTime.UtcNow,
                    .UpdatedAt = DateTime.UtcNow
                }
            )
        End Sub
    End Class
End Namespace
