using AutoMapper;
using EnterpriseWPFApp.Application.DTOs;
using EnterpriseWPFApp.Application.Validators;
using EnterpriseWPFApp.Domain.Entities;
using EnterpriseWPFApp.Infrastructure.UnitOfWork;
using EnterpriseWPFApp.Shared.Exceptions;
using EnterpriseWPFApp.Shared.Logging;
using EnterpriseWPFApp.Shared.Validation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EnterpriseWPFApp.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;

        public EmployeeService(IUnitOfWork unitOfWork, IMapper mapper, ILogger logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public EmployeeDTO? GetEmployeeById(int id)
        {
            try
            {
                _logger.LogInfo($"Fetching employee by ID: {id}");
                var employee = _unitOfWork.Employees.GetById(id);
                
                if (employee == null)
                    throw new BusinessException($"Employee with ID {id} not found", "EMPLOYEE_NOT_FOUND");

                return _mapper.Map<EmployeeDTO>(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching employee by ID: {id}", ex);
                throw;
            }
        }

        public IList<EmployeeDTO> GetAllEmployees()
        {
            try
            {
                _logger.LogInfo("Fetching all employees");
                var employees = _unitOfWork.Employees.GetAll();
                return _mapper.Map<IList<EmployeeDTO>>(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error fetching all employees", ex);
                throw;
            }
        }

        public IList<EmployeeDTO> GetEmployeesByDepartment(int departmentId)
        {
            try
            {
                _logger.LogInfo($"Fetching employees by department: {departmentId}");
                var employees = _unitOfWork.Employees.GetByDepartment(departmentId);
                return _mapper.Map<IList<EmployeeDTO>>(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching employees by department: {departmentId}", ex);
                throw;
            }
        }

        public EmployeeDTO CreateEmployee(EmployeeDTO employeeDto)
        {
            try
            {
                _logger.LogInfo($"Creating new employee: {employeeDto.FirstName} {employeeDto.LastName}");

                var validationResult = ValidateEmployee(employeeDto);
                if (!validationResult.IsValid)
                    throw new BusinessException(
                        $"Validation failed: {string.Join(", ", validationResult.Errors.Select(e => e.Message))}",
                        "VALIDATION_ERROR");

                var existingEmployee = _unitOfWork.Employees.GetByEmployeeCode(employeeDto.EmployeeCode);
                if (existingEmployee != null)
                    throw new BusinessException($"Employee code '{employeeDto.EmployeeCode}' already exists", "DUPLICATE_EMPLOYEE_CODE");

                var employee = _mapper.Map<Employee>(employeeDto);
                employee.CreatedDate = DateTime.Now;

                _unitOfWork.BeginTransaction();
                var createdEmployee = _unitOfWork.Employees.Add(employee);
                _unitOfWork.SaveChanges();
                _unitOfWork.CommitTransaction();

                _logger.LogInfo($"Employee created successfully with ID: {createdEmployee.Id}");
                return _mapper.Map<EmployeeDTO>(createdEmployee);
            }
            catch (Exception ex)
            {
                _unitOfWork.RollbackTransaction();
                _logger.LogError("Error creating employee", ex);
                throw;
            }
        }

        public EmployeeDTO UpdateEmployee(EmployeeDTO employeeDto)
        {
            try
            {
                _logger.LogInfo($"Updating employee: {employeeDto.Id}");

                var validationResult = ValidateEmployee(employeeDto);
                if (!validationResult.IsValid)
                    throw new BusinessException(
                        $"Validation failed: {string.Join(", ", validationResult.Errors.Select(e => e.Message))}",
                        "VALIDATION_ERROR");

                var existingEmployee = _unitOfWork.Employees.GetById(employeeDto.Id);
                if (existingEmployee == null)
                    throw new BusinessException($"Employee with ID {employeeDto.Id} not found", "EMPLOYEE_NOT_FOUND");

                _mapper.Map(employeeDto, existingEmployee);
                existingEmployee.ModifiedDate = DateTime.Now;

                _unitOfWork.BeginTransaction();
                var updatedEmployee = _unitOfWork.Employees.Update(existingEmployee);
                _unitOfWork.SaveChanges();
                _unitOfWork.CommitTransaction();

                _logger.LogInfo($"Employee updated successfully: {updatedEmployee.Id}");
                return _mapper.Map<EmployeeDTO>(updatedEmployee);
            }
            catch (Exception ex)
            {
                _unitOfWork.RollbackTransaction();
                _logger.LogError("Error updating employee", ex);
                throw;
            }
        }

        public void DeleteEmployee(int id)
        {
            try
            {
                _logger.LogInfo($"Deleting employee: {id}");

                var employee = _unitOfWork.Employees.GetById(id);
                if (employee == null)
                    throw new BusinessException($"Employee with ID {id} not found", "EMPLOYEE_NOT_FOUND");

                _unitOfWork.BeginTransaction();
                _unitOfWork.Employees.Delete(employee);
                _unitOfWork.SaveChanges();
                _unitOfWork.CommitTransaction();

                _logger.LogInfo($"Employee deleted successfully: {id}");
            }
            catch (Exception ex)
            {
                _unitOfWork.RollbackTransaction();
                _logger.LogError($"Error deleting employee: {id}", ex);
                throw;
            }
        }

        public ValidationResult ValidateEmployee(EmployeeDTO employeeDto)
        {
            return EmployeeValidator.Validate(employeeDto);
        }
    }
}