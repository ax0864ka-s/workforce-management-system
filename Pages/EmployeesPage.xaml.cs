using Informatics.TimeStampingProgram.ViewModel;

namespace Informatics.TimeStampingProgram.Pages;

[QueryProperty(nameof(AdminMode), "adminMode")]
public partial class EmployeesPage : ContentPage
{
    private readonly EmployeesViewModel _viewModel;

    private bool _adminMode;
    public bool AdminMode
    {
        get => _adminMode;
        set
        {
            _adminMode = value;
            _viewModel.IsAdmin = value;
        }
    }

    public EmployeesPage(EmployeesViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        var viewModel = BindingContext as EmployeesViewModel;
        viewModel?.RefreshCommand.Execute(null);
    }
}