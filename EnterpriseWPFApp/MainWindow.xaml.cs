using EnterpriseWPFApp.Presentation.ViewModels;
using System.Windows;

namespace EnterpriseWPFApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// 
    /// DESIGN PATTERNS:
    /// - MVVM Pattern: MainWindow (View) binds to EmployeeViewModel
    /// - Dependency Injection: ViewModel injected via constructor
    /// - Data Binding: Automatic binding to ViewModel properties
    /// 
    /// WORKFLOW:
    /// 1. App.xaml.cs creates EmployeeViewModel (via DI)
    /// 2. MainWindow receives ViewModel in constructor
    /// 3. DataContext = ViewModel (enables all XAML binding)
    /// 4. When MainWindow loaded, execute LoadEmployeesCommand
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Default constructor for XAML designer support.
        /// Calls InitializeComponent() to parse XAML.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Constructor with EmployeeViewModel injection.
        /// Called by App.xaml.cs via Dependency Injection.
        /// 
        /// PATTERN: Constructor Injection - ViewModel passed to View
        /// </summary>
        public MainWindow(EmployeeViewModel viewModel) : this()
        {
            // Set DataContext to ViewModel
            // All XAML {Binding} expressions resolve to ViewModel properties
            // PATTERN: Binding Pattern - Two-way data binding
            DataContext = viewModel;

            // When window fully loaded, load employees
            // This populates the DataGrid with initial data
            // Loaded event fires after all UI initialized
            Loaded += (s, e) => viewModel.LoadEmployeesCommand.Execute(null);
        }
    }
}