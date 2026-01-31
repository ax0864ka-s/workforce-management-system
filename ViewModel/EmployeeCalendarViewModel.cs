using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.TimeStampingProgram.Interfaces;
using Informatics.TimeStampingProgram.Models;
using Informatics.TimeStampingProgram.Pages;
using Informatics.TimeStampingProgram.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.ViewModel;

public partial class EmployeeCalendarViewModel : BaseViewModel
{
    private string? _empNo;
    public string? EmpNo
    {
        get => _empNo;
        set
        {
            _empNo = value;
            _ = LoadWorkDataAsync();
        }
    }

    [ObservableProperty]
    private int currentYear;

    [ObservableProperty]
    private int currentMonth;

    public ObservableCollection<string> Months { get; } = new()
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };

    public ObservableCollection<int> Years { get; } = new()
    {
        DateTime.Now.Year - 5,
        DateTime.Now.Year - 4,
        DateTime.Now.Year - 3,
        DateTime.Now.Year - 2,
        DateTime.Now.Year - 1,
        DateTime.Now.Year,
        DateTime.Now.Year + 1,
        DateTime.Now.Year + 2,
        DateTime.Now.Year + 3,
        DateTime.Now.Year + 4,
        DateTime.Now.Year + 5
    };

    [ObservableProperty]
    private bool day29Visible;

    [ObservableProperty]
    private bool day30Visible;

    [ObservableProperty]
    private bool day31Visible;

    public ObservableCollection<WorkRecord> WorkRecords { get; } = new();
    public ObservableCollection<WorkShift> WorkShifts { get; } = new();


    //Constructor:
    public EmployeeCalendarViewModel(IWorkRecordService workRecordService, IWorkShiftService workShiftService)
    {
        _workRecordService = workRecordService;
        _workShiftService = workShiftService;

        //Set default values:
        CurrentYear = DateTime.Now.Year;
        CurrentMonth = DateTime.Now.Month - 1;

        UpdateDayVisibility();

        //Initialize commands:
        DecreaseMonthCommand = new RelayCommand(DecreaseMonth);
        IncreaseMonthCommand = new RelayCommand(IncreaseMonth);
        RefreshDateCommand = new RelayCommand(UpdateDayVisibility);
        GetCurrentDateCommand = new RelayCommand(GetCurrentDate);

        ShowWorkShiftsForDayCommand = new RelayCommand<string?>(ShowWorkShiftsForDay);
        CreateWorkShiftForDayCommand = new RelayCommand<string?>(CreateWorkShiftForDay);
        ShowWorkRecordsForDayCommand = new RelayCommand<string?>(ShowWorkRecordsForDay);
        
    }

    //Services:
    private readonly IWorkRecordService _workRecordService;
    private readonly IWorkShiftService _workShiftService;

    public IRelayCommand RefreshDateCommand { get; }
    public IRelayCommand GetCurrentDateCommand { get; }
    public IRelayCommand DecreaseMonthCommand { get; }
    public IRelayCommand IncreaseMonthCommand { get; }

    public IRelayCommand<string> ShowWorkShiftsForDayCommand { get; }
    public IRelayCommand<string> CreateWorkShiftForDayCommand { get; }

    public IRelayCommand<string> ShowWorkRecordsForDayCommand { get; }

    partial void OnCurrentMonthChanged(int value)
    {
        UpdateDayVisibility();
        _ = LoadWorkDataAsync();
    }

    partial void OnCurrentYearChanged(int value)
    {
        UpdateDayVisibility();
        _ = LoadWorkDataAsync();
    }

    //Function to get current date:
    public void GetCurrentDate()
    {
        CurrentYear = DateTime.Now.Year;
        CurrentMonth = DateTime.Now.Month - 1;
        UpdateDayVisibility();
    }

    //Function to update visibility of days based on month and year:
    public void UpdateDayVisibility()
    {
        int daysInMonth = DateTime.DaysInMonth(CurrentYear, CurrentMonth + 1);
        Day29Visible = daysInMonth >= 29;
        Day30Visible = daysInMonth >= 30;
        Day31Visible = daysInMonth == 31;
    }

    //Task for going back one month:
    public void DecreaseMonth()
    {
        if (CurrentMonth == 0)
        {
            CurrentMonth = 11;
            CurrentYear--;
        }
        else
        {
            CurrentMonth--;
        }
        UpdateDayVisibility();
    }

    //Task for going forward one month:
    public void IncreaseMonth()
    {
        if (CurrentMonth == 11)
        {
            CurrentMonth = 0;
            CurrentYear++;
        }
        else
        {
            CurrentMonth++;
        }
        UpdateDayVisibility();
    }

    public async Task LoadWorkDataAsync()
    {
        if (IsBusy || string.IsNullOrWhiteSpace(EmpNo))
            return;
        try
        {
            IsBusy = true;
            WorkRecords.Clear();
            WorkShifts.Clear();

            DateTime firstDayOfMonth = new DateTime(CurrentYear, CurrentMonth + 1, 1);

            var records = await _workRecordService.GetWorkRecordsByEmpNoAndMonthAsync(EmpNo, firstDayOfMonth);
            foreach (var record in records)
            {
                WorkRecords.Add(record);
            }
            OnPropertyChanged(nameof(WorkRecords));

            var shifts = await _workShiftService.GetWorkShiftsByEmpNoAndMonthAsync(EmpNo, firstDayOfMonth);
            foreach (var shift in shifts)
            {
                WorkShifts.Add(shift);
            }
            OnPropertyChanged(nameof(WorkShifts));
        }
        catch (Exception ex)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Failed to load employee work data. Please try again.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }

    //Function for opening shifts for a specific day:
    public async void ShowWorkShiftsForDay(string? day)
    {
        if (string.IsNullOrWhiteSpace(EmpNo))
            return;

        if (!int.TryParse(day, out int dayInt))
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Invalid day selected.", "OK");
            return;
        }

        DateTime selectedDate;
        try
        {
            selectedDate = new DateTime(CurrentYear, CurrentMonth + 1, dayInt);
        }
        catch (ArgumentOutOfRangeException)
        {

            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Selected day is out of range for the current month.", "OK");
            return;
        }
        await Shell.Current.GoToAsync($"{nameof(WorkShiftsPage)}?empNo={EmpNo}&date={selectedDate.ToString("yyyy-MM-dd")}&adminMode={IsAdmin}");
    }

    //Function for creating a new shift for a specific day:
    public async void CreateWorkShiftForDay(string? day)
    {
        if (!IsAdmin || string.IsNullOrWhiteSpace(EmpNo))
            return;

        if (!int.TryParse(day, out int dayInt))
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Invalid day selected.", "OK");
            return;
        }

        DateTime selectedDate;
        try
        {
            selectedDate = new DateTime(CurrentYear, CurrentMonth + 1, dayInt);
        }
        catch (ArgumentOutOfRangeException)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Selected day is out of range for the current month.", "OK");
            return;
        }

        if (selectedDate.Date < DateTime.Today)
        {
            // Past date → show work records
            await Shell.Current.GoToAsync($"{nameof(WorkRecordsPage)}?empNo={EmpNo}&date={selectedDate.ToString("yyyy-MM-dd")}&adminMode={IsAdmin}&newRecord=true");

        }
        else
        {
            await Shell.Current.GoToAsync($"{nameof(WorkShiftsPage)}?empNo={EmpNo}&date={selectedDate.ToString("yyyy-MM-dd")}&adminMode={IsAdmin}&newShift=true");
        }

    }

    //Function for opening work records for a specific day:
    public async void ShowWorkRecordsForDay(string? day)
    {
        if (string.IsNullOrWhiteSpace(EmpNo))
            return;

        if (!int.TryParse(day, out int dayInt))
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Invalid day selected.", "OK");
            return;
        }

        DateTime selectedDate;
        try
        {
            selectedDate = new DateTime(CurrentYear, CurrentMonth + 1, dayInt);
        }
        catch (ArgumentOutOfRangeException)
        {
            await App.Current?.Windows[0]?.Page?.DisplayAlert("Error!", "Selected day is out of range for the current month.", "OK");
            return;
        }
        await Shell.Current.GoToAsync($"{nameof(WorkRecordsPage)}?empNo={EmpNo}&date={selectedDate.ToString("yyyy-MM-dd")}&adminMode={IsAdmin}");
    }

}
