using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Firebase.Auth;
using Firebase.Database.Streaming;
using FirebaseWorkout.Model;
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
		private readonly IDBAccessService _dbService;
		private List<AppUser> _allUsers; //List of users to be displayed

		[ObservableProperty]
		private bool _isBusy;

		[ObservableProperty]
		private string _users;

		[ObservableProperty]
		private string _name;

		public Command? GetAllUsersCommand { get { return new Command(GetUsersListFromDB); } }
	
		public MainPageViewModel(IAlertService alertService, IDBAccessService dbService)
		{
			_alertService = alertService;
			_dbService = dbService;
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
	
		///////////////////////////////////////////////////////////////////`
		
		private async void GetUsersListFromDB(object obj)
		{
			IsBusy = true; // Set IsBusy to true to indicate loading state
						   // This command can be used to fetch all users from the database
						   // For example, it could be bound to a button to refresh the user list
			_allUsers = await (_dbService as FirebaseRealtimeService)!.GetAllUserAsync();


			if(_allUsers.Count > 0)
			{
				FillUsersList();
			}
			else
				Users = "No users found.";

			IsBusy = false; // Set IsBusy to false after loading is complete			
		}

		private void FillUsersList()
		{
			Users = "Users List:";
			foreach (var user in _allUsers)
			{
				Users += $"\n{user.FirstName} - {user.UserEmail}";
			}
		}

		internal void OnAppearing()
		{
#if ANDROID
			//Android.Util.Log.Debug("Gradiento", "UsersList Loading");
#endif
			GetAllUsersCommand?.Execute(null); //Load userslist from db
		}		
	}
}
