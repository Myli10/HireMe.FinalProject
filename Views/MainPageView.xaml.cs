using FirebaseWorkout.ViewModels;

namespace FirebaseWorkout.Views;

public partial class MainPageView : ContentPage
{
	public MainPageView(MainPageViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		// Optionally, you can call a method to load data when the page appears
		if (BindingContext is MainPageViewModel viewModel)
		{
			viewModel.OnAppearing();
		}
	}
	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		// Optionally, you can call a method to clean up when the page disappears
		if (BindingContext is MainPageViewModel viewModel)
		{
			viewModel.OnDisappearing();
		}
	}
}