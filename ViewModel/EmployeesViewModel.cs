using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.TimeStampingProgram.Interfaces;
using Informatics.TimeStampingProgram.Models;
using Informatics.TimeStampingProgram.Pages;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.ViewModel;

public partial class EmployeesViewModel : BaseViewModel
{
    private readonly IEmployeeService _employeeService;
    public ObservableCollection<Employee> Employees { get; } = new();


    public EmployeesViewModel(IEmployeeService employeeService)
    {
        _employeeService = employeeService;

        RefreshCommand = new AsyncRelayCommand(LoadEmployees);
        SelectEmployeeCommand = new RelayCommand<string>(SelectEmployee);
        AddEmployeeCommand = new RelayCommand(AddEmployee);
    }

    //Commands:
    public IAsyncRelayCommand RefreshCommand { get; }
    public IRelayCommand<string> SelectEmployeeCommand { get; }
    public IRelayCommand AddEmployeeCommand { get; }

    //Function for loading employees from database:
    public async Task LoadEmployees()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            Employees.Clear();
            var employees = await _employeeService.GetEmployeesAsync();

            foreach (var employee in employees)
            {
                Employees.Add(employee);
            }
        }
        catch (Exception ex)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Failed to load employees. Check your internet connection.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }

    //Function for selecting an employee from the list:
    public async void SelectEmployee(string empNo)
    {
        // Navigate to the EmployeeDetailPage, passing the employee number and admin mode as query parameters
        await Shell.Current.GoToAsync($"{nameof(EmployeeDetailsPage)}?empno={empNo}&adminMode={IsAdmin}");
    }

    //Function for adding a new employee:
    public async void AddEmployee()
    {
        // Navigate to the EmployeeDetailPage without an employee number to create a new employee
        await Shell.Current.GoToAsync($"{nameof(EmployeeDetailsPage)}?adminMode={IsAdmin}");
    }
}
