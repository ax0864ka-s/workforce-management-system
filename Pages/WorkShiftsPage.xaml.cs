using Informatics.TimeStampingProgram.ViewModel;

namespace Informatics.TimeStampingProgram.Pages;

[QueryProperty(nameof(EmployeeNo), "empNo")]
[QueryProperty(nameof(SelectedDate), "date")]
[QueryProperty(nameof(IsAdmin), "adminMode")]
[QueryProperty(nameof(NewShift), "newShift")]
public partial class WorkShiftsPage : ContentPage
{
	private readonly WorkShiftsViewModel _viewModel;

    public bool NewShift { get; set; }

    private string _employeeNo = string.Empty;
    public string EmployeeNo
    {
        get => _employeeNo;
        set
        {
            _employeeNo = value;
            _viewModel.EmpNo = value;
        }
    }
	public string SelectedDate
	{
        set
        {
            if (DateTime.TryParse(value, out var date))
            {
                _viewModel.SelectedDate = date;
            }
        }
    } 

    public string IsAdmin
    {
        set
        {
            if (bool.TryParse(value, out var isAdmin))
                _viewModel.IsAdmin = isAdmin;
        }
    }

    public WorkShiftsPage(WorkShiftsViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        if (!string.IsNullOrWhiteSpace(EmployeeNo))
        {
            if (NewShift)
            {
                _viewModel.CreateNewWorkShift();
            } else
            {
                await _viewModel.LoadWorkShiftsAsync(EmployeeNo, _viewModel.SelectedDate);
            }   
        }
    }
}