using Informatics.TimeStampingProgram.ViewModel;

namespace Informatics.TimeStampingProgram.Pages;

[QueryProperty(nameof(AdminMode), "adminMode")]
[QueryProperty(nameof(EmpNo), "empNo")]
public partial class EmployeeCalendarPage : ContentPage
{
	private readonly EmployeeCalendarViewModel _viewModel;

    public string? EmpNo
    {
        set
        {
            _viewModel.EmpNo = value;
        }
    }

    public string? AdminMode
    {
        set
        {
            if (bool.TryParse(value, out var isAdmin))
            {
                _viewModel.Title = isAdmin ? "Calendar (Admin)" : "Calendar";
                _viewModel.IsAdmin = isAdmin;
            }
        }
    }

    public EmployeeCalendarPage(EmployeeCalendarViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
    
}