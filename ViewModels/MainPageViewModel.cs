using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Firebase.Auth;
using Firebase.Database.Streaming;
using FirebaseWorkout.Model;
using FirebaseWorkout.Service;
using FirebaseWorkout.Service.DBService;
using FirebaseWorkout.Service.DBService.Firebase;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.ViewModels
{
	public partial class MainPageViewModel: ObservableObject
	{
		private readonly IAlertService _alertService;
		private readonly IAppUserRepository _dbService;
		
		IDisposable? _dbSubscription; // Cancel subscription to db updates when not needed

		private List<AppUser> _allUsers = new(); //List of users to be displayed

		[ObservableProperty]
		private bool _isBusy;

		[ObservableProperty]
		private string _users;

		[ObservableProperty]
		private string _name;

		//public Command? GetAllUsersCommand { get { return new Command(GetUsersListFromDB); } }
	
		public MainPageViewModel(IAlertService alertService, IAppUserRepository dbService)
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
		private void SubscribeToDbUpdates()
		{
			//if (_dbSubscription != null) return;

			//_dbSubscription = (_dbService as FirebaseRealtimeService)!.SubscribeToUserChanges()
			//	.Subscribe(item =>
			//	{
			//		//Update UI on main thread
			//		//Shell.Current.Dispatcher.Dispatch(() =>
			//		MainThread.BeginInvokeOnMainThread(() =>
			//		{
			//			if (item.EventType == FirebaseEventType.InsertOrUpdate)
			//			{
			//				AddOrUpdateUser(item.Object);
			//			}
			//			else if (item.EventType == FirebaseEventType.Delete)
			//			{
			//				// משתמשים ב-Key למחיקה בטוחה
			//				RemoveUser(item.Key);
			//			}
			//			FillUsersList();
			//		});
			//	},
			//	ex => Debug.WriteLine($"Error: {ex.Message}"));
		}

		private void AddOrUpdateUser(AppUser item)
		{
			//Check if user already exists in the list
			var index = _allUsers.FindIndex(u => u.Id == item.Id);

			if (index != -1) // המשתמש קיים - נחליף אותו במיקום שלו
			{
				_allUsers[index] = item;
			}
			else // משתמש חדש - נוסיף לרשימה
			{
				_allUsers.Add(item);
			}
		}

		private void RemoveUser(string userId)
		{
			var item = _allUsers.Where(u => u.Id == userId).FirstOrDefault();
			if (item != null)
			{
				_allUsers.Remove(item);
			}
		}

		private async void GetUsersListFromDB(object obj)
		{
			//IsBusy = true; // Set IsBusy to true to indicate loading state
			//			   // This command can be used to fetch all users from the database
			//			   // For example, it could be bound to a button to refresh the user list
			//var list = await (_dbService as FirebaseRealtimeService)!.GetAllUserAsync();


			//if(list.Count > 0)
			//{
			//	_allUsers.Clear();
			//	foreach (var user in list) _allUsers.Add(user);
			//	FillUsersList();
			//}
			//else
			//	Users = "No users found.";

			//IsBusy = false; // Set IsBusy to false after loading is complete			
		}

		private void FillUsersList()
		{
			Users = "Users List:";
			foreach (var user in _allUsers)
			{
				Users += $"\n{user.FirstName} - {user.UserEmail}";
			}
		}

		private void CancelDbSubscription()
		{
			_dbSubscription?.Dispose();
			_dbSubscription = null;
		}

		internal void OnAppearing()
		{
#if ANDROID
			//Android.Util.Log.Debug("Gradiento", "UsersList Loading");
#endif
			//GetAllUsersCommand?.Execute(null); //Load userslist from db
			SubscribeToDbUpdates(); //Subscribe to db updates
		}

		internal void OnDisappearing()
		{
			CancelDbSubscription();
		}
	}
}
