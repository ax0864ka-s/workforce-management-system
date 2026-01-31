using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.TimeStampingProgram.Interfaces;
using Informatics.TimeStampingProgram.Models;
using Informatics.TimeStampingProgram.Pages;
using Microsoft.Maui.Controls; // for [QueryProperty]
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Informatics.TimeStampingProgram.ViewModel;

public partial class EmployeeDetailsViewModel : BaseViewModel
{
    // This gets populated by Shell from the query string (?empno=...)
    private string? _empNo;
    public string? EmpNo
    {
        get => _empNo;
        set
        {
            if (SetProperty(ref _empNo, value) && !string.IsNullOrWhiteSpace(value))
            {
                _ = LoadEmployeeAsync(value); // fire-and-forget load
            }
        }
    }


    private readonly IEmployeeService _employeeService;
    private readonly IWorkRecordService _workRecordService;
    private readonly IWorkShiftService _workShiftService;

    [ObservableProperty]
    private Employee employee = new();

    [ObservableProperty]
    private ObservableCollection<WorkShift> upcomingShifts = new();

    [ObservableProperty] 
    private bool canClockIn = false;
    [ObservableProperty] 
    private bool canClockOut = false;
    [ObservableProperty]
    private decimal comingSalary;

    public EmployeeDetailsViewModel(IEmployeeService employeeService, IWorkRecordService workRecordService, IWorkShiftService workShiftService)
    {
        _employeeService = employeeService;
        _workRecordService = workRecordService;
        _workShiftService = workShiftService;

        SaveEmployeeCommand = new AsyncRelayCommand(SaveEmployeeAsync);
        DeleteEmployeeCommand = new AsyncRelayCommand(DeleteEmployeeAsync);
        OpenCalendarCommand = new RelayCommand<string?>(OpenCalendarAsync);

        ClockInCommand = new AsyncRelayCommand(ClockInAsync, () => CanClockIn);
        ClockOutCommand = new AsyncRelayCommand(ClockOutAsync, () => CanClockOut);
    }

    public IAsyncRelayCommand SaveEmployeeCommand { get; }
    public IAsyncRelayCommand DeleteEmployeeCommand { get; }
    public IRelayCommand<string?> OpenCalendarCommand { get; }
    public IAsyncRelayCommand ClockInCommand { get; }
    public IAsyncRelayCommand ClockOutCommand { get; }

    public async Task LoadEmployeeAsync(string empNo)
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            if (!string.IsNullOrEmpty(empNo))
            {
                Employee = await _employeeService.GetEmployeeByNoAsync(empNo);

                if (Employee != null)
                {
                    //Retrieve 3 upcoming shifts locally:
                    UpcomingShifts.Clear();
                    foreach (var shift in Employee.WorkShifts)
                    {
                        if (UpcomingShifts.Count >= 3)
                            break;
                        else if (shift.StartTime >= DateTime.Now)
                            UpcomingShifts.Add(shift);
                    }

                    await RefreshClockButtonsAsync();
                    //await LoadUpcomingShiftsAsync();
                    await LoadComingSalaryAsync();
                } 
                else
                {
                    await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", $"Could not load employee {empNo}. Please try again.", "OK");
                    await Shell.Current.GoToAsync("..");
                }
            }
            else
            {
                Employee = new Employee();
            }
        }
        catch (Exception)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", $"Could not load employee {empNo}. Please try again.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task SaveEmployeeAsync()
    {
        if (IsBusy) return;

        try
        {
            if (string.IsNullOrWhiteSpace(Employee?.Name))
            {
                await App.Current.MainPage.DisplayAlert("Validation Error",
                    "Employee name cannot be empty.", "OK");
                return;
            }

            if (Employee.HourlyRate <= 0)
            {
                await App.Current.MainPage.DisplayAlert("Validation Error",
                    "Hourly rate must be grater than 0.", "OK");
                return;
            }
            IsBusy = true;
            await _employeeService.SaveEmployeeAsync(Employee);

            if (Employee.EmployeeID == 0)
                await Shell.Current.GoToAsync("..");

        }
        catch (Exception)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Could not save employee. Please try again.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task DeleteEmployeeAsync()
    {
        if (IsBusy) return;

        bool confirm = await App.Current.MainPage.DisplayAlert(
            "Delete Employee",
            $"Warning; sure you want to delete employee '{employee.Number}'?\nThis cannot be undone and will delete all shift and previous workrecords!",
            "Delete", "Cancel");

        if (!confirm) return;

        try
        {
            IsBusy = true;

            await _employeeService.DeleteEmployeeAsync(Employee);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Could not delete employee. Please try again.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async void OpenCalendarAsync(string? empNo)
    {
        if (string.IsNullOrWhiteSpace(empNo))
            return;

        await Shell.Current.GoToAsync($"{nameof(EmployeeCalendarPage)}?adminMode={IsAdmin}&empNo={empNo}");
    }

    private async Task RefreshClockButtonsAsync()
    {
        if (Employee?.EmployeeID > 0)
        {
            var open = await _workRecordService.GetOpenWorkRecordForEmployeeAsync(Employee.EmployeeID);
            CanClockIn = open == null;
            CanClockOut = open != null;
        }
        else
        {
            CanClockIn = false;
            CanClockOut = false;
        }

        ClockInCommand.NotifyCanExecuteChanged();
        ClockOutCommand.NotifyCanExecuteChanged();
    }

    private async Task ClockInAsync()
    {
        if (IsBusy || Employee?.EmployeeID <= 0) return;

        try
        {
            IsBusy = true;

            // Prevent double clock-in
            var open = await _workRecordService.GetOpenWorkRecordForEmployeeAsync(Employee.EmployeeID);
            if (open != null)
            {
                await App.Current?.MainPage?.DisplayAlert("Info", "Already clocked in.", "OK");
                return;
            }

            var record = new WorkRecord
            {
                // Number is generated by the proc; not set here
                ClockInTime = DateTime.Now,     // or DateTime.UtcNow
                ClockOutTime = null,
                EmployeeID = Employee.EmployeeID
            };

            await _workRecordService.SaveWorkRecordAsync(record);

            await RefreshClockButtonsAsync();
        }
        catch (Exception ex)
        {
            await App.Current?.MainPage?.DisplayAlert(
                "Clock In error",
                $"{ex.GetType().Name}: {ex.Message}\n{ex.InnerException?.Message}",
                "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ClockOutAsync()
    {
        if (IsBusy || Employee?.EmployeeID <= 0) return;

        try
        {
            IsBusy = true;

            var open = await _workRecordService.GetOpenWorkRecordForEmployeeAsync(Employee.EmployeeID);
            if (open == null)
            {
                await App.Current?.MainPage?.DisplayAlert("Clock Out",
                    "No open work record to close.", "OK");
                return;
            }

            open.ClockOutTime = DateTime.Now; // or DateTime.UtcNow
            await _workRecordService.SaveWorkRecordAsync(open);

            await RefreshClockButtonsAsync();
        }
        catch
        {
            await App.Current?.MainPage?.DisplayAlert("Clock Out error",
                "Could not end work record.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    //Unused since 2025-10-26:
    private async Task LoadUpcomingShiftsAsync()
    {
        if (Employee == null || Employee.EmployeeID <= 0)
            return;

        try
        {
            var shifts = await _workShiftService.GetNextThreeShiftsByEmployeeIDAsync(Employee.EmployeeID);

            UpcomingShifts.Clear();
            foreach (var shift in shifts)
                UpcomingShifts.Add(shift);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error loading upcoming shifts: {ex.Message}");
        }
    }

    private async Task LoadComingSalaryAsync()
    {
        if (Employee == null || Employee.EmployeeID <= 0)
            return;

        try
        {
            ComingSalary = await _workRecordService.GetComingSalaryByEmployeeIDAsync(Employee.EmployeeID);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error loading coming salary: {ex.Message}");
        }
    }
}