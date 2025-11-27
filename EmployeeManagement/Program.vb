Imports Microsoft.AspNetCore.Builder
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting
Imports Microsoft.EntityFrameworkCore
Imports EmployeeManagement.Data

Module Program
    Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)

        ' Add services to the container
        builder.Services.AddControllers().AddJsonOptions(Sub(options)
            options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
        End Sub)
        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen()

        ' Configure SQLite database
        builder.Services.AddDbContext(Of EmployeeDbContext)(Sub(options)
            options.UseSqlite("Data Source=employees.db")
        End Sub)

        ' Configure CORS for local development
        builder.Services.AddCors(Sub(options)
            options.AddPolicy("AllowAll", Sub(policy)
                policy.AllowAnyOrigin() _
                      .AllowAnyMethod() _
                      .AllowAnyHeader()
            End Sub)
        End Sub)

        Dim app = builder.Build()

        ' Configure the HTTP request pipeline
        If app.Environment.IsDevelopment() Then
            app.UseSwagger()
            app.UseSwaggerUI()
        End If

        app.UseCors("AllowAll")
        app.UseDefaultFiles()
        app.UseStaticFiles()
        app.UseRouting()
        app.MapControllers()

        ' Ensure database is created and migrated
        Using scope = app.Services.CreateScope()
            Dim context = scope.ServiceProvider.GetRequiredService(Of EmployeeDbContext)()
            context.Database.EnsureCreated()
        End Using

        Console.WriteLine("Employee Management Application is running!")
        Console.WriteLine("Open http://localhost:5050 in your browser")
        Console.WriteLine("API available at http://localhost:5050/api/employees")
        Console.WriteLine("Swagger UI available at http://localhost:5050/swagger")

        app.Run()
    End Sub
End Module
