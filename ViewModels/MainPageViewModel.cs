using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FirebaseWorkout.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.ViewModels
{
	public partial class MainPageViewModel: ObservableObject
	{
		private readonly IAlertService _alertService;

		[ObservableProperty]
		private string _users;

		[ObservableProperty]
		private string _name;
		public MainPageViewModel(IAlertService alertService)
		{
			_alertService = alertService;
			Name = "Welcome " + (App.Current as App)!.CurrentUser?.FirstName ?? "stranger";
			Users = "Users List...";
		}

		[RelayCommand]
		private async Task SignOut()
		{
			bool confirm = await Shell.Current.DisplayAlert("Sign Out", "Are you sure you want to sign out?", "Yes", "No");
			if (confirm)
			{
				//(App.Current as App)!.CurrentUser = null;
				//Application.Current!.Windows[0].Page = new AppShell();
				await _alertService.ShowAlertAsync("Firebase App", "Sign Out", "Ok");
			}
		}

		[RelayCommand]
		private async Task Add()
		{
			await _alertService.ShowAlertAsync("Firebase App", "Add User","Ok");
		}

		[RelayCommand]
		private async Task Remove()
		{
			bool confirm = await Shell.Current.DisplayAlert("Firebase App", "Remove User?", "Yes","No");
		}
	}
}
