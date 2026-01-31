namespace Informatics.TimeStampingProgram
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Pages.EmployeesPage), typeof(Pages.EmployeesPage));
            Routing.RegisterRoute(nameof(Pages.EmployeeDetailsPage), typeof(Pages.EmployeeDetailsPage));
            Routing.RegisterRoute(nameof(Pages.EmployeeCalendarPage), typeof(Pages.EmployeeCalendarPage));
            Routing.RegisterRoute(nameof(Pages.WorkShiftsPage), typeof(Pages.WorkShiftsPage));
            Routing.RegisterRoute(nameof(Pages.WorkRecordsPage), typeof(Pages.WorkRecordsPage));
        }
    }
}
