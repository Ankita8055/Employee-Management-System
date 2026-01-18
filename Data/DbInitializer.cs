using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context, IAuthService authService)
        {
            context.Database.EnsureCreated(); // Works for rapid prototyping/local. For Prod, Migrate() is better.

            // Look for any departments.
            if (context.Departments.Any())
            {
                return;   // DB has been seeded
            }

            var departments = new Department[]
            {
                new Department{DepartmentName="IT"},
                new Department{DepartmentName="HR"},
                new Department{DepartmentName="Finance"},
                new Department{DepartmentName="Sales"}
            };
            foreach (var d in departments)
            {
                context.Departments.Add(d);
            }
            context.SaveChanges();

            // Seed Employees
            var adminPassword = authService.HashPassword("Admin123");
            var managerPassword = authService.HashPassword("Manager123");
            var employeePassword = authService.HashPassword("User123");

            var employees = new Employee[]
            {
                new Employee{FullName="System Admin", Email="admin@company.com", Phone="1234567890", DepartmentId=departments[0].DepartmentId, Role=UserRole.Admin, DateOfJoining=DateTime.Parse("2020-01-01"), PasswordHash=adminPassword, IsActive=true},
                new Employee{FullName="John Manager", Email="manager@company.com", Phone="1234567890", DepartmentId=departments[0].DepartmentId, Role=UserRole.Manager, DateOfJoining=DateTime.Parse("2021-01-01"), PasswordHash=managerPassword, IsActive=true},
                new Employee{FullName="Jane Doe", Email="jane@company.com", Phone="1234567890", DepartmentId=departments[0].DepartmentId, Role=UserRole.Employee, DateOfJoining=DateTime.Parse("2022-01-01"), PasswordHash=employeePassword, IsActive=true},
                 new Employee{FullName="Bob Smith", Email="bob@company.com", Phone="1234567890", DepartmentId=departments[1].DepartmentId, Role=UserRole.Employee, DateOfJoining=DateTime.Parse("2022-05-01"), PasswordHash=employeePassword, IsActive=true}
            };

            foreach (var e in employees)
            {
                context.Employees.Add(e);
            }
            context.SaveChanges();

            // Seed Leaves
            var leaves = new Leave[]
            {
                new Leave{EmployeeId=employees[2].EmployeeId, LeaveType=LeaveType.Casual, FromDate=DateTime.Now.AddDays(5), ToDate=DateTime.Now.AddDays(6), Reason="Personal work", Status=LeaveStatus.Pending, AppliedDate=DateTime.Now},
                 new Leave{EmployeeId=employees[3].EmployeeId, LeaveType=LeaveType.Sick, FromDate=DateTime.Now.AddDays(10), ToDate=DateTime.Now.AddDays(12), Reason="Fever", Status=LeaveStatus.Approved, AppliedDate=DateTime.Now.AddDays(-2)}
            };
             foreach (var l in leaves)
            {
                context.Leaves.Add(l);
            }
            context.SaveChanges();
        }
    }
}
