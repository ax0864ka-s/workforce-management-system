using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.TimeStampingProgram.Interfaces;
using Informatics.TimeStampingProgram.Models;
using Informatics.TimeStampingProgram.Pages;
using System;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.ViewModel;

public partial class StartViewModel : BaseViewModel
{
    private readonly IEmployeeService _employeeService;

    public StartViewModel(IEmployeeService employeeService)
    {
        _employeeService = employeeService;

        OpenEmployeesAdminCommand = new RelayCommand(OpenAdminEmployees);
        OpenEmployeeByNumberCommand = new AsyncRelayCommand<string?>(OpenEmployeeByNumber);
    }

    public IRelayCommand OpenEmployeesAdminCommand { get; }
    public IAsyncRelayCommand<string?> OpenEmployeeByNumberCommand { get; }

    [ObservableProperty]
    private string? empNo;

    //Function to open as specific employee:
    private async Task OpenEmployeeByNumber(string? empNo)
    {
        if (IsBusy)
            return;

        Employee? employee = null;

        var input = empNo?.Trim();
        if (string.IsNullOrWhiteSpace(input))
        {
            await Shell.Current.DisplayAlert("Missing number", "Please enter an employee number.", "OK");
            return;
        }

        try
        {
            IsBusy = true;

            // Validate existence BEFORE navigating
            employee = await _employeeService.GetEmployeeByNoAsync(input);
            if (employee == null)
            {
                await Shell.Current.DisplayAlert("Not found", $"No employee with number '{input}' was found.", "OK");
                return;
            }
            else
            {
                // Navigate using string-based query parameters (works with QueryProperty)
                await Shell.Current.GoToAsync($"{nameof(EmployeeDetailsPage)}?empno={employee?.Number}&adminMode=false");
            }
        }
        catch (Exception ex) {
            await Shell.Current.DisplayAlert("Error", "An error occurred while retrieving the employee. Please try again.", "OK");
            return;
        }
        finally
        {
            IsBusy = false;
        }
    }

    //Function to open employees list as admin:
    public async void OpenAdminEmployees()
    {
        await Shell.Current.GoToAsync($"{nameof(EmployeesPage)}?adminMode=true");
    }
}