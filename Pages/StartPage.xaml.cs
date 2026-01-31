using Informatics.TimeStampingProgram.ViewModel;

namespace Informatics.TimeStampingProgram.Pages;

public partial class StartPage : ContentPage
{
    private readonly StartViewModel _viewModel;

    public StartPage(StartViewModel viewModel)
	{
        InitializeComponent();
		BindingContext = viewModel;
    }

	protected override void OnAppearing()
    {
        base.OnAppearing();
    }
}