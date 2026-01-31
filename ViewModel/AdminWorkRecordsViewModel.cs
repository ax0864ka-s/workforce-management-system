using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.TimeStampingProgram.Interfaces;
using Informatics.TimeStampingProgram.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Informatics.TimeStampingProgram.ViewModel;

public partial class AdminWorkRecordsViewModel : BaseViewModel
{
    private readonly IEmployeeService _employeeService;
    private readonly IWorkRecordService _workRecordService;

    [ObservableProperty]
    private WorkRecord currentWorkRecord;

    [ObservableProperty]
    private DateTime currentInDate;

    [ObservableProperty]
    private TimeSpan currentInTime;

    [ObservableProperty]
    private DateTime currentOutDate;

    [ObservableProperty]
    private TimeSpan currentOutTime;

    [ObservableProperty]
    private bool previousRecordAvailable;

    [ObservableProperty]
    private bool nextRecordAvailable;

    public ObservableCollection<WorkRecord> WorkRecords { get; } = new();

    public DateTime SelectedDate { get; set; }
    public string EmpNo { get; set; } = string.Empty;

    // Commands
    public IRelayCommand PreviousRecordCommand { get; }
    public IRelayCommand NextRecordCommand { get; }
    public IAsyncRelayCommand SaveRecordCommand { get; }
    public IAsyncRelayCommand DeleteRecordCommand { get; }

    public AdminWorkRecordsViewModel(IEmployeeService employeeService, IWorkRecordService workRecordService)
    {
        _employeeService = employeeService;
        _workRecordService = workRecordService;

        SelectedDate = DateTime.Now;

        PreviousRecordCommand = new RelayCommand(SelectPreviousRecord);
        NextRecordCommand = new RelayCommand(SelectNextRecord);
        SaveRecordCommand = new AsyncRelayCommand(SaveCurrentRecordAsync);
        DeleteRecordCommand = new AsyncRelayCommand(DeleteCurrentRecordAsync);
    }

    //Function to load work records for a specific employee and date:
    public async Task LoadWorkRecordsAsync()
    {
        if (IsBusy || string.IsNullOrWhiteSpace(EmpNo))
            return;

        try
        {
            IsBusy = true;
            WorkRecords.Clear();
            PreviousRecordAvailable = false;
            NextRecordAvailable = false;

            var records = await _workRecordService.GetWorkRecordsByEmpNoAndDateAsync(EmpNo, SelectedDate);
            if (records.IsNullOrEmpty())
            {
                await App.Current?.Windows[0]?.Page?.DisplayAlert("Info", "No work records found for the selected date.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            foreach (var record in records.OrderBy(r => r.ClockInTime))
                WorkRecords.Add(record);

            CurrentWorkRecord = WorkRecords.FirstOrDefault();
            LoadEditorFieldsFromCurrent();

            if (WorkRecords.Count > 1)
                NextRecordAvailable = true;

            Title = IsAdmin
                ? $"Work Records - {SelectedDate:yyyy-MM-dd} (Admin)"
                : $"Work Records - {SelectedDate:yyyy-MM-dd}";
        }
        catch (Exception ex)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Failed to load work records. Please try again.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }

    //Function for creating a new work record:
    public void CreateNewWorkRecord()
    {
        Title = $"New Work Record ({SelectedDate:yyyy-MM-dd})";

        CurrentWorkRecord = new WorkRecord
        {
            ClockInTime = SelectedDate.Date,
            ClockOutTime = SelectedDate.Date.AddHours(8) // default 8-hour shift
        };

        CurrentInDate = CurrentWorkRecord.ClockInTime.Date;
        CurrentInTime = CurrentWorkRecord.ClockInTime.TimeOfDay;
        CurrentOutDate = CurrentWorkRecord.ClockOutTime.Value.Date;
        CurrentOutTime = CurrentWorkRecord.ClockOutTime.Value.TimeOfDay;

        PreviousRecordAvailable = false;
        NextRecordAvailable = false;
    }

    //Function to move to the previous record:
    public void SelectPreviousRecord()
    {
        if (CurrentWorkRecord == null || WorkRecords.IsNullOrEmpty())
            return;

        int currentIndex = WorkRecords.IndexOf(CurrentWorkRecord);
        if (currentIndex > 0)
        {
            CurrentWorkRecord = WorkRecords[currentIndex - 1];
            LoadEditorFieldsFromCurrent();

            NextRecordAvailable = true;
            PreviousRecordAvailable = currentIndex - 1 > 0;
        }
    }

    //Function to move to the next record:
    public void SelectNextRecord()
    {
        if (CurrentWorkRecord == null || WorkRecords.IsNullOrEmpty())
            return;

        int currentIndex = WorkRecords.IndexOf(CurrentWorkRecord);
        if (currentIndex < WorkRecords.Count - 1)
        {
            CurrentWorkRecord = WorkRecords[currentIndex + 1];
            LoadEditorFieldsFromCurrent();

            PreviousRecordAvailable = true;
            NextRecordAvailable = currentIndex + 1 < WorkRecords.Count - 1;
        }
    }

    //Helper to sync date/time fields with current record:
    private void LoadEditorFieldsFromCurrent()
    {
        if (CurrentWorkRecord == null)
            return;

        CurrentInDate = CurrentWorkRecord.ClockInTime.Date;
        CurrentInTime = CurrentWorkRecord.ClockInTime.TimeOfDay;

        if (CurrentWorkRecord.ClockOutTime.HasValue)
        {
            CurrentOutDate = CurrentWorkRecord.ClockOutTime.Value.Date;
            CurrentOutTime = CurrentWorkRecord.ClockOutTime.Value.TimeOfDay;
        }
        else
        {
            CurrentOutDate = CurrentInDate;
            CurrentOutTime = CurrentInTime + TimeSpan.FromHours(8);
        }
    }

    //Function for saving the current record (create or update)
    public async Task SaveCurrentRecordAsync()
    {
        bool newRecord = false;

        if (IsBusy || CurrentWorkRecord == null)
            return;

        try
        {
            IsBusy = true;

            //Validate time:
            DateTime newIn = CurrentInDate.Date + CurrentInTime;
            DateTime newOut = CurrentOutDate.Date + CurrentOutTime;
            CurrentWorkRecord.ClockInTime = newIn;
            CurrentWorkRecord.ClockOutTime = newOut;

            if (newOut < newIn)
            {
                await App.Current?.Windows[0]?.Page?.DisplayAlert("Validation", "Clock-out cannot be before Clock-in.", "OK");
                return;
            }

            //If this is a new WorkRecord lacking an EmployeeID, set it:
            if (CurrentWorkRecord.EmployeeID == 0 && !string.IsNullOrWhiteSpace(EmpNo))
            {
                var employee = await _employeeService.GetEmployeeByNoAsync(EmpNo);
                if (employee != null)
                {
                    CurrentWorkRecord.EmployeeID = employee.EmployeeID;
                    newRecord = true;
                }
                else
                {
                    await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Failed to find employee for the work record.", "OK");
                    return;
                }
            }

            // Overlap validation
            var existingRecords = await _workRecordService.GetWorkRecordsByEmpNoAndDateAsync(EmpNo, newIn.Date);
            var others = existingRecords.Where(r => r.WorkRecordID != CurrentWorkRecord.WorkRecordID);
            var overlappingRecord = others.FirstOrDefault(r => newIn < r.ClockOutTime && newOut > r.ClockInTime);

            if (overlappingRecord != null)
            {
                await App.Current?.Windows[0]?.Page?.DisplayAlert(
                    "Overlapping Error",
                    $"The specified time range overlaps with work record {overlappingRecord.Number} with time period {overlappingRecord.ClockInTime:HH:mm} - {overlappingRecord.ClockOutTime:HH:mm}.",
                    "OK");
                return;
            }


            CurrentWorkRecord.ClockInTime = newIn;
            CurrentWorkRecord.ClockOutTime = newOut;

            await _workRecordService.SaveWorkRecordAsync(CurrentWorkRecord);

            if (newRecord)
            {
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await LoadWorkRecordsAsync();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(((SqlException)ex).Message);
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Failed to save work record. Please try again.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    //Function for deleting the current record:
    public async Task DeleteCurrentRecordAsync()
    {
        if (IsBusy || CurrentWorkRecord == null)
            return;

        try
        {
            IsBusy = true;

            bool confirm = await App.Current?.Windows[0]?.Page?.DisplayAlert(
                "Confirm Delete",
                "Are you sure you want to delete this work record?", "Yes", "No");

            if (!confirm)
                return;

            await _workRecordService.DeleteWorkRecordAsync(CurrentWorkRecord);

            if (WorkRecords.Count == 1)
            {
                WorkRecords.Clear();
                await Shell.Current.GoToAsync("..");
                return;
            }

            WorkRecords.Remove(CurrentWorkRecord);
            if (WorkRecords.Any())
            {
                CurrentWorkRecord = WorkRecords.First();
                LoadEditorFieldsFromCurrent();
            }
        }
        catch (Exception)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Failed to delete work record. Please try again.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}