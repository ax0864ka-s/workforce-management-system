using Informatics.TimeStampingProgram.ViewModel;
using Microsoft.Maui.Controls;

namespace Informatics.TimeStampingProgram.Pages;

[QueryProperty(nameof(EmployeeNo), "empno")]
[QueryProperty(nameof(AdminMode), "adminMode")]
public partial class EmployeeDetailsPage : ContentPage
{
    private readonly EmployeeDetailsViewModel _viewModel;

    public string EmployeeNo { get; set; } = string.Empty;

    public string? AdminMode
    {
        set
        {
            if (bool.TryParse(value, out var isAdmin))
            {
                _viewModel.IsAdmin = isAdmin;
                _viewModel.Title = isAdmin ? "Employee Details (Admin)" : "Employee Details";
            }
        }
    }

    public EmployeeDetailsPage(EmployeeDetailsViewModel viewModel)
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
        await _viewModel.LoadEmployeeAsync(EmployeeNo);
    }
}
}