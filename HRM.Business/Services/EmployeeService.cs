using System;
using System.Collections.Generic;
using System.Linq;
using HRM.Data.Entities;
using HRM.Data.Repositories;

namespace HRM.Business.Services
{
    public interface IEmployeeService
    {
        Employee GetEmployeeById(int id);
        IEnumerable<Employee> GetAllEmployees();
        IEnumerable<Employee> GetActiveEmployees();
        IEnumerable<Employee> GetEmployeesByDepartment(int departmentId);
        IEnumerable<Employee> GetEmployeesByManager(int managerId);
        Employee CreateEmployee(Employee employee);
        bool UpdateEmployee(Employee employee);
        bool DeleteEmployee(int id);
        bool TerminateEmployee(int id, DateTime terminationDate, string reason);
        IEnumerable<Employee> SearchEmployees(string searchTerm);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public Employee GetEmployeeById(int id)
        {
            return _unitOfWork.Employees.GetById(id);
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return _unitOfWork.Employees.GetAll();
        }

        public IEnumerable<Employee> GetActiveEmployees()
        {
            return _unitOfWork.Employees
                .Find(e => e.Status == EmployeeStatus.Active && !e.IsDeleted);
        }

        public IEnumerable<Employee> GetEmployeesByDepartment(int departmentId)
        {
            return _unitOfWork.Employees
                .Find(e => e.DepartmentID == departmentId && !e.IsDeleted);
        }

        public IEnumerable<Employee> GetEmployeesByManager(int managerId)
        {
            return _unitOfWork.Employees
                .Find(e => e.ManagerID == managerId && !e.IsDeleted);
        }

        public Employee CreateEmployee(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            // Validate unique employee code
            var existingEmployee = _unitOfWork.Employees
                .SingleOrDefault(e => e.EmployeeCode == employee.EmployeeCode);

            if (existingEmployee != null)
                throw new InvalidOperationException($"Employee code {employee.EmployeeCode} already exists.");

            // Validate unique email
            existingEmployee = _unitOfWork.Employees
                .SingleOrDefault(e => e.Email == employee.Email);

            if (existingEmployee != null)
                throw new InvalidOperationException($"Email {employee.Email} already exists.");

            employee.CreatedAt = DateTime.UtcNow;
            employee.Status = EmployeeStatus.Active;

            _unitOfWork.Employees.Add(employee);
            _unitOfWork.Complete();

            return employee;
        }

        public bool UpdateEmployee(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            var existingEmployee = _unitOfWork.Employees.GetById(employee.EmployeeID);
            if (existingEmployee == null)
                return false;

            employee.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Employees.Update(employee);
            return _unitOfWork.Complete() > 0;
        }

        public bool DeleteEmployee(int id)
        {
            var employee = _unitOfWork.Employees.GetById(id);
            if (employee == null)
                return false;

            // Soft delete
            employee.IsDeleted = true;
            employee.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Employees.Update(employee);
            return _unitOfWork.Complete() > 0;
        }

        public bool TerminateEmployee(int id, DateTime terminationDate, string reason)
        {
            var employee = _unitOfWork.Employees.GetById(id);
            if (employee == null)
                return false;

            employee.Status = EmployeeStatus.Terminated;
            employee.TerminationDate = terminationDate;
            employee.TerminationReason = reason;
            employee.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Employees.Update(employee);
            return _unitOfWork.Complete() > 0;
        }

        public IEnumerable<Employee> SearchEmployees(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetActiveEmployees();

            searchTerm = searchTerm.ToLower();

            return _unitOfWork.Employees.AsQueryable()
                .Where(e => !e.IsDeleted && (
                    e.EmployeeCode.ToLower().Contains(searchTerm) ||
                    e.FirstName.ToLower().Contains(searchTerm) ||
                    e.LastName.ToLower().Contains(searchTerm) ||
                    e.Email.ToLower().Contains(searchTerm)
                ))
                .ToList();
        }
    }
}
