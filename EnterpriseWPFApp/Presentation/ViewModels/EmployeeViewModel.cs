using EnterpriseWPFApp.Application.DTOs;
using EnterpriseWPFApp.Application.Services;
using EnterpriseWPFApp.Presentation.Commands;
using EnterpriseWPFApp.Shared.Logging;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace EnterpriseWPFApp.Presentation.ViewModels
{
    /// <summary>
    /// EmployeeViewModel for WPF UI.
    /// Manages presentation logic and user interactions.
    /// Acts as bridge between View (XAML) and Model (Service).
    /// 
    /// DESIGN PATTERNS:
    /// - MVVM Pattern - ViewModel encapsulates presentation logic
    /// - Observer Pattern - INotifyPropertyChanged notifies UI of changes
    /// - Command Pattern - Commands encapsulate user actions
    /// - Binding Pattern - Two-way data binding between VM and View
    /// - Dependency Injection - Services injected, not instantiated
    /// 
    /// SOLID PRINCIPLES:
    /// - Single Responsibility - Only presentation logic (not business, not data access)
    /// - Dependency Inversion - Depends on IEmployeeService (abstraction)
    /// - Open/Closed - Easy to add new commands without changing existing
    /// - Interface Segregation - Implements INotifyPropertyChanged interface
    /// 
    /// WPF BINDING:
    /// - XAML binds to public properties: {Binding Employees}
    /// - When property changes, OnPropertyChanged() fires PropertyChanged event
    /// - WPF UI automatically updates to reflect changes
    /// - Commands handle button clicks and user actions
    /// </summary>
    public class EmployeeViewModel : ViewModelBase // Extends ViewModelBase for INotifyPropertyChanged
    {
        // ============================================
        // INJECTED DEPENDENCIES
        // ============================================
        /// <summary>
        /// Employee business logic service.
        /// Handles all employee operations (CRUD, validation).
        /// PATTERN: Dependency Injection - Injected, not instantiated
        /// </summary>
        private readonly IEmployeeService _employeeService;

        /// <summary>
        /// Logger for recording user actions and errors.
        /// PATTERN: Dependency Injection - Abstracted via interface
        /// </summary>
        private readonly ILogger _logger;

        // ============================================
        // VIEW STATE PROPERTIES
        // ============================================
        /// <summary>
        /// Observable collection of employees for DataGrid binding.
        /// ObservableCollection = INotifyCollectionChanged + INotifyPropertyChanged
        /// When collection changes (Add, Remove, etc.), UI automatically updates.
        /// PATTERN: Observable Pattern - Notifies observers of state changes
        /// WPF BINDING: {Binding Employees}
        /// </summary>
        private ObservableCollection<EmployeeDTO> _employees;
        public ObservableCollection<EmployeeDTO> Employees
        {
            // Getter returns current collection
            get => _employees;
            // Setter uses SetProperty for change notification
            // Calls OnPropertyChanged() to notify UI
            set => SetProperty(ref _employees, value);
        }

        /// <summary>
        /// Currently selected employee in DataGrid.
        /// When user selects row in grid, this updates.
        /// PATTERN: Selection Pattern - Track active selection
        /// WPF BINDING: {Binding SelectedEmployee, Mode=TwoWay}
        /// </summary>
        private EmployeeDTO? _selectedEmployee;
        public EmployeeDTO? SelectedEmployee
        {
            get => _selectedEmployee;
            set => SetProperty(ref _selectedEmployee, value);
        }

        /// <summary>
        /// Current employee being edited in form.
        /// Bound to TextBox fields for data entry.
        /// PATTERN: Form Binding - Bind form fields to employee properties
        /// WPF BINDING: {Binding CurrentEmployee.FirstName}
        /// </summary>
        private EmployeeDTO _currentEmployee;
        public EmployeeDTO CurrentEmployee
        {
            get => _currentEmployee;
            set => SetProperty(ref _currentEmployee, value);
        }

        /// <summary>
        /// Loading state flag. True while async operation in progress.
        /// Disables buttons to prevent user interaction during operation.
        /// PATTERN: State Management - Track loading state
        /// </summary>
        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        /// <summary>
        /// Status message displayed in status bar.
        /// Shows operation results or error messages.
        /// PATTERN: Status Pattern - Display operation feedback
        /// WPF BINDING: {Binding StatusMessage}
        /// </summary>
        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // ============================================
        // COMMANDS
        // ============================================
        /// <summary>
        /// Command for loading all employees from database.
        /// Triggered by "Refresh" button click.
        /// PATTERN: Command Pattern - Encapsulates user action
        /// Can execute only when not already loading: o => !IsLoading
        /// </summary>
        public ICommand LoadEmployeesCommand { get; }

        /// <summary>
        /// Command for creating new employee.
        /// Triggered by "Add Employee" button click.
        /// Can execute only when not loading and current employee exists
        /// </summary>
        public ICommand AddEmployeeCommand { get; }

        /// <summary>
        /// Command for updating selected employee.
        /// Triggered by "Update Employee" button click.
        /// Can execute only when an employee is selected
        /// </summary>
        public ICommand UpdateEmployeeCommand { get; }

        /// <summary>
        /// Command for deleting selected employee.
        /// Triggered by "Delete Employee" button click.
        /// Can execute only when an employee is selected
        /// </summary>
        public ICommand DeleteEmployeeCommand { get; }

        /// <summary>
        /// Command for starting new employee entry.
        /// Triggered by "New" button click.
        /// Clears form for new employee entry
        /// </summary>
        public ICommand NewEmployeeCommand { get; }

        // ============================================
        // CONSTRUCTOR - DEPENDENCY INJECTION
        // ============================================
        /// <summary>
        /// Constructor performs dependency injection and initializes VM.
        /// PATTERN: Constructor Injection - Dependencies provided at creation
        /// PATTERN: MVVM Pattern - Initialize properties and commands
        /// </summary>
        public EmployeeViewModel(IEmployeeService employeeService, ILogger logger)
        {
            // Guard clauses: Validate dependencies
            _employeeService = employeeService ?? throw new ArgumentNullException(nameof(employeeService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            // Initialize observable collections
            // PATTERN: Collection Pattern - Initialize with empty collection
            _employees = new ObservableCollection<EmployeeDTO>();

            // Initialize form with new employee (for new entry)
            _currentEmployee = new EmployeeDTO();

            // Initialize status message
            _statusMessage = "Ready";

            // ============================================
            // COMMAND INITIALIZATION
            // ============================================
            // RelayCommand: WPF ICommand implementation
            // Syntax: new RelayCommand(execute action, can execute predicate)
            // PATTERN: Command Pattern - Execute method + CanExecute predicate

            // Load employees command
            // Execute: () => LoadEmployees()
            // CanExecute: o => !IsLoading (disable during loading)
            LoadEmployeesCommand = new RelayCommand(o => LoadEmployees(), o => !IsLoading);

            // Add employee command
            // CanExecute: not loading and current employee not null
            AddEmployeeCommand = new RelayCommand(o => AddEmployee(), o => !IsLoading && CurrentEmployee != null);

            // Update employee command
            // CanExecute: not loading and employee selected
            UpdateEmployeeCommand = new RelayCommand(o => UpdateEmployee(), o => !IsLoading && SelectedEmployee != null);

            // Delete employee command
            // CanExecute: not loading and employee selected
            DeleteEmployeeCommand = new RelayCommand(o => DeleteEmployee(), o => !IsLoading && SelectedEmployee != null);

            // New employee command
            // Always executable (no constraints)
            NewEmployeeCommand = new RelayCommand(o => NewEmployee());
        }

        // ============================================
        // COMMAND HANDLERS (Methods called by commands)
        // ============================================
        /// <summary>
        /// Loads all employees from database and populates collection.
        /// OPERATION: Database read (SELECT all employees)
        /// PATTERN: Command Handler - Executes command action
        /// UI FLOW: User clicks Refresh -> LoadEmployeesCommand fires -> LoadEmployees() called
        /// </summary>
        private void LoadEmployees()
        {
            try
            {
                // Set loading state (disables buttons)
                IsLoading = true;

                // Log operation start
                _logger.LogInfo("Loading employees");

                // Call service to get all employees from database
                // PATTERN: Service Locator - Service returns employees
                var employees = _employeeService.GetAllEmployees();

                // Clear existing collection (for refresh scenario)
                Employees.Clear();

                // Add fetched employees to collection
                // Observable collection fires notification for each Add
                // UI DataGrid automatically updates
                foreach (var emp in employees)
                    Employees.Add(emp);

                // Update status message
                // Bound to StatusMessage in status bar, UI updates automatically
                StatusMessage = $"Loaded {Employees.Count} employees";

                // Log successful load
                _logger.LogInfo($"Employees loaded successfully: {Employees.Count}");
            }
            catch (Exception ex)
            {
                // On error, display error message in status bar
                StatusMessage = $"Error loading employees: {ex.Message}";

                // Log error with stack trace for debugging
                _logger.LogError("Error loading employees", ex);
            }
            finally
            {
                // Always reset loading state (re-enable buttons)
                IsLoading = false;
            }
        }

        /// <summary>
        /// Creates new employee using CurrentEmployee form data.
        /// OPERATION: Database write (INSERT new employee)
        /// </summary>
        private void AddEmployee()
        {
            try
            {
                IsLoading = true;

                _logger.LogInfo("Adding new employee");

                // Call service to create employee
                // Service handles validation, duplicate checking, transaction
                var createdEmployee = _employeeService.CreateEmployee(CurrentEmployee);

                // Add newly created employee to collection
                // UI automatically updates with new row
                Employees.Add(createdEmployee);

                // Update status message
                StatusMessage = "Employee added successfully";

                // Reset form for new entry
                NewEmployee();

                _logger.LogInfo($"Employee added: {createdEmployee.Id}");
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error adding employee: {ex.Message}";
                _logger.LogError("Error adding employee", ex);
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Updates selected employee with form data.
        /// OPERATION: Database write (UPDATE employee)
        /// </summary>
        private void UpdateEmployee()
        {
            try
            {
                IsLoading = true;

                // Safety check: SelectedEmployee must exist
                if (SelectedEmployee == null) return;

                _logger.LogInfo($"Updating employee: {SelectedEmployee.Id}");

                // Call service to update employee
                var updatedEmployee = _employeeService.UpdateEmployee(SelectedEmployee);

                // Find updated employee in collection and replace it
                var index = Employees.IndexOf(SelectedEmployee);
                if (index >= 0)
                    Employees[index] = updatedEmployee; // Collection fires notification

                StatusMessage = "Employee updated successfully";

                _logger.LogInfo($"Employee updated: {updatedEmployee.Id}");
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error updating employee: {ex.Message}";
                _logger.LogError("Error updating employee", ex);
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Deletes selected employee.
        /// OPERATION: Database write (soft DELETE)
        /// </summary>
        private void DeleteEmployee()
        {
            try
            {
                IsLoading = true;

                // Safety check: SelectedEmployee must exist
                if (SelectedEmployee == null) return;

                _logger.LogInfo($"Deleting employee: {SelectedEmployee.Id}");

                // Call service to delete employee
                _employeeService.DeleteEmployee(SelectedEmployee.Id);

                // Remove deleted employee from collection
                // Observable collection fires notification, UI updates
                Employees.Remove(SelectedEmployee);

                StatusMessage = "Employee deleted successfully";

                _logger.LogInfo($"Employee deleted: {SelectedEmployee.Id}");
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error deleting employee: {ex.Message}";
                _logger.LogError("Error deleting employee", ex);
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Resets form for new employee entry.
        /// Clears CurrentEmployee and sets default values.
        /// Called after successful create or by "New" button.
        /// </summary>
        private void NewEmployee()
        {
            // Create fresh employee DTO with default values
            CurrentEmployee = new EmployeeDTO
            {
                HireDate = DateTime.Now,
                DateOfBirth = DateTime.Now.AddYears(-30) // Default 30-year-old
            };

            // Update status
            StatusMessage = "Ready to create new employee";
        }
    }
}