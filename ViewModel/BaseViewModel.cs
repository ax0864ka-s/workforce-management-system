using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.ViewModel;

/// <summary>
/// BaseViewModel provides common properties for all ViewModels,
/// including loading state (`IsBusy`) and page title (`Title`).
/// </summary>
public partial class BaseViewModel : ObservableObject
{
    /// <summary>
    /// Indicates whether a long-running operation is in progress.
    /// Used to prevent duplicate actions and show loading indicators.
    /// </summary>
    [ObservableProperty]
    private bool isBusy;

    /// <summary>
    /// Title of the page.
    /// </summary>
    [ObservableProperty]
    private string title = string.Empty;

    /// <summary>
    /// Admin mode property.
    /// </summary>
    [ObservableProperty]
    private bool isAdmin;
}
