using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.TimeStampingProgram.Interfaces;
using Informatics.TimeStampingProgram.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.ViewModel;

public partial class WorkShiftsViewModel : BaseViewModel
{
    [ObservableProperty]
    private WorkShift currentWorkShift;

    [ObservableProperty]
    private DateTime currentStartDate;

    [ObservableProperty]
    private TimeSpan currentStartTime;

    [ObservableProperty]
    private DateTime currentEndDate;

    [ObservableProperty]
    private TimeSpan currentEndTime;

    [ObservableProperty]
    private bool previousShiftAvailable;

    [ObservableProperty]
    private bool nextShiftAvailable;

    public ObservableCollection<WorkShift> WorkShifts { get; } = new();

    public DateTime SelectedDate { get; set; }
    public string EmpNo { get; set; }

    public WorkShiftsViewModel(IWorkShiftService workShiftService, IEmployeeService employeeService)
    {
        SelectedDate = DateTime.Now;
        _workShiftService = workShiftService;
        _employeeService = employeeService;

        PreviousShiftCommand = new RelayCommand(SelectPreviousShift);
        NextShiftCommand = new RelayCommand(SelectNextShift);
        SaveShiftCommand = new AsyncRelayCommand(SaveCurrentShiftAsync);
        DeleteShiftCommand = new AsyncRelayCommand(DeleteCurrentShiftAsync);
    }

    //Commands:
    public IRelayCommand PreviousShiftCommand { get; }
    public IRelayCommand NextShiftCommand { get; }
    public IAsyncRelayCommand SaveShiftCommand { get; }
    public IAsyncRelayCommand DeleteShiftCommand { get; }

    private readonly IWorkShiftService _workShiftService;
    private readonly IEmployeeService _employeeService;

    //Function to load work shifts for an employee on a specific date:
    public async Task LoadWorkShiftsAsync(string empNo, DateTime date)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;

            WorkShifts.Clear();
            PreviousShiftAvailable = false;
            NextShiftAvailable = false;
            var shifts = await _workShiftService.GetWorkShiftsByEmpNoAndDateAsync(empNo, date);
            if (shifts.IsNullOrEmpty())
            {
                await App.Current?.Windows[0]?.Page?.DisplayAlert("Info", "No work shifts found for the selected date.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            } else
            {
                foreach (var shift in shifts)
                {
                    WorkShifts.Add(shift);
                }

                CurrentWorkShift = WorkShifts?.FirstOrDefault();
                CurrentStartDate = CurrentWorkShift.StartTime.Date;
                CurrentStartTime = CurrentWorkShift.StartTime.TimeOfDay;
                CurrentEndDate = CurrentWorkShift.EndTime.Date;
                CurrentEndTime = CurrentWorkShift.EndTime.TimeOfDay;


                OnPropertyChanged(nameof(WorkShifts));
                
                if (WorkShifts.Count > 1)
                    NextShiftAvailable = true;

                Title = IsAdmin ? $"Work Shifts - {SelectedDate:yyyy-MM-dd} (Admin)" : $"Work Shifts - {SelectedDate:yyyy-MM-dd}";
            }
        }
        catch (Exception ex)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Failed to load work shifts. Please try again.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }

    //Function for initiating a new work shift:
    public void CreateNewWorkShift()
    {
        Title = "New Work Shift (" + (SelectedDate.ToString("yyyy-MM-dd")) + ")";

        CurrentWorkShift = new WorkShift
        {
            StartTime = SelectedDate.Date,
            EndTime = SelectedDate.Date.AddHours(8) // Default to 8-hour shift
        };
        CurrentStartDate = CurrentWorkShift.StartTime.Date;
        CurrentStartTime = CurrentWorkShift.StartTime.TimeOfDay;
        CurrentEndDate = CurrentWorkShift.EndTime.Date;
        CurrentEndTime = CurrentWorkShift.EndTime.TimeOfDay;
        PreviousShiftAvailable = false;
        NextShiftAvailable = false;
    }

    //Function for going to the previous work shift:
    public void SelectPreviousShift()
    {
        if (CurrentWorkShift == null || WorkShifts.IsNullOrEmpty())
            return;

        int currentIndex = WorkShifts.IndexOf(CurrentWorkShift);

        if (currentIndex > 0)
        {
            CurrentWorkShift = WorkShifts[currentIndex - 1];
            CurrentStartDate = CurrentWorkShift.StartTime.Date;
            CurrentStartTime = CurrentWorkShift.StartTime.TimeOfDay;
            CurrentEndDate = CurrentWorkShift.EndTime.Date;
            CurrentEndTime = CurrentWorkShift.EndTime.TimeOfDay;

            NextShiftAvailable = true;
            PreviousShiftAvailable = currentIndex - 1 > 0;
        }
    }

    //Function for going to the next work shift:
    public void SelectNextShift()
    {
        if (CurrentWorkShift == null || WorkShifts.IsNullOrEmpty())
            return;
        int currentIndex = WorkShifts.IndexOf(CurrentWorkShift);
        if (currentIndex < WorkShifts.Count - 1)
        {
            CurrentWorkShift = WorkShifts[currentIndex + 1];
            CurrentStartDate = CurrentWorkShift.StartTime.Date;
            CurrentStartTime = CurrentWorkShift.StartTime.TimeOfDay;
            CurrentEndDate = CurrentWorkShift.EndTime.Date;
            CurrentEndTime = CurrentWorkShift.EndTime.TimeOfDay;

            PreviousShiftAvailable = true;
            NextShiftAvailable = currentIndex + 1 < WorkShifts.Count - 1;
        }
    }

    //Function for saving the current work shift:
    public async Task SaveCurrentShiftAsync()
    {
        bool newShift = false;

        if (IsBusy || CurrentWorkShift == null)
            return;

        try
        {
            IsBusy = true;

            //Validate time:
            DateTime newStartTime = CurrentStartDate.Date + CurrentStartTime;
            DateTime newEndTime = CurrentEndDate.Date + CurrentEndTime;
            CurrentWorkShift.StartTime = newStartTime;
            CurrentWorkShift.EndTime = newEndTime;

            if (CurrentWorkShift.EndTime <= CurrentWorkShift.StartTime)
            {
                await App.Current?.Windows[0]?.Page?.DisplayAlert("Validation Error", "End time must be after start time.", "OK");
                return;
            }

            //If this is a new WorkShift lacking an EmployeeID, set it:
            if (CurrentWorkShift.EmployeeID == 0 && !string.IsNullOrWhiteSpace(EmpNo))
            {
                var employee = await _employeeService.GetEmployeeByNoAsync(EmpNo);
                if (employee != null)
                {
                    CurrentWorkShift.EmployeeID = employee.EmployeeID;
                    newShift = true;
                }
                else
                {
                    await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Failed to find employee for the work shift. Please try again.", "OK");
                    return;
                }
            }

             // validation: check for overlapping work shifts
            var existingShifts = await _workShiftService.GetWorkShiftsByEmpNoAndDateAsync(EmpNo, newStartTime.Date);
            var others = existingShifts.Where(r => r.WorkShiftID != CurrentWorkShift.WorkShiftID);
            var overlappingShift = others.FirstOrDefault(r => newStartTime < r.EndTime && newEndTime > r.StartTime);

            if (overlappingShift != null)
            {
                await App.Current?.Windows[0]?.Page?.DisplayAlert(
                    "Overlapping Error",
                    $"The specified time range overlaps with work shift {overlappingShift.Number} with time period {overlappingShift.StartTime:HH:mm} - {overlappingShift.EndTime:HH:mm}.",
                    "OK");
                return;
            }

            CurrentWorkShift.StartTime = newStartTime;
            CurrentWorkShift.EndTime = newEndTime;

            await _workShiftService.SaveWorkShiftAsync(CurrentWorkShift);

            //If the shift changes date, reload the shifts:
            if (!newShift && CurrentWorkShift.StartTime.Date != SelectedDate.Date)
            {
                await LoadWorkShiftsAsync(EmpNo, SelectedDate);
            } else if (newShift)
            {
                //If it was a new shift, go back after saving:
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(((SqlException)ex).Message);
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Failed to save work shift. Please try again.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    //Function for deleting the current work shift:
    public async Task DeleteCurrentShiftAsync()
    {
        if (IsBusy || CurrentWorkShift == null)
            return;
        try
        {
            IsBusy = true;
            bool confirm = await App.Current?.Windows[0]?.Page?.DisplayAlert("Confirm Delete", "Are you sure you want to delete this work shift?", "Yes", "No");
            if (!confirm)
                return;

            await _workShiftService.DeleteWorkShiftAsync(CurrentWorkShift);

            //If this was the last shift on the date, clear the list:
            if (WorkShifts.Count == 1)
            {
                WorkShifts.Clear();
            }
        }
        catch (Exception ex)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Failed to delete work shift. Please try again.", "OK");
        }
        finally
        {
            IsBusy = false;

            //After deletion, check if this was the last shift and go back if so:
            if (WorkShifts.Count == 0)
            {
                await Shell.Current.GoToAsync("..");
            } else
            {
                //else, load the shifts again:
                await LoadWorkShiftsAsync(EmpNo, SelectedDate);
            }
        }
    }
}
