//See https://aka.ms/new-console-template for more information
using Cohort_3CSharp;
using System.Linq.Expressions;

List<Employee> employees = new List<Employee>();
employees.Add(new Employee() { Id = 101, Name = "Ben", Experrience = 4, Salary = 300000 });
employees.Add(new Employee() { Id = 102, Name = "Augustine", Experrience = 5, Salary = 900000 });
employees.Add(new Employee() { Id = 103, Name = "Grace", Experrience = 3, Salary = 240000 });
employees.Add(new Employee() { Id = 104, Name = "Joy", Experrience = 6, Salary = 10000000 }); 
employees.Add(new Employee() { Id = 105, Name = "Leonard", Experrience = 6, Salary = 850000 });
employees.Add(new Employee() { Id = 106, Name = "Tom", Experrience = 7, Salary = 15000000 });


Employee.PromoteEmployee(employees,p => p.Experrience >= 5);

//=> LambdaExpression



