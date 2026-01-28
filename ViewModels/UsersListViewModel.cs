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
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FirebaseWorkout.ViewModels
{
	public partial class UsersListViewModel : ObservableObject
	{
		private readonly IAppLogger _appLogger;
		private readonly IAlertService _alertService;
		private readonly IAppUserRepository _dbService;

		IDisposable? _dbSubscription; // Cancel subscription to db updates when not needed
		private List<AppUser> _allUsers = new(); //List of users to be displayed

		[ObservableProperty]
		private bool _isBusy;

		//public Command? GetAllUsersCommand { get { return new Command(GetUsersListFromDB); } }

		public UsersListViewModel(IAlertService alertService, IAppUserRepository dbService, IAppLogger appLogger)
		{
			_appLogger = appLogger;
			_alertService = alertService;
			_dbService = dbService;			
		}

		///////////////////////////////////////////////////////////////////`
		private void SubscribeToDbUpdates()
		{
			if (_dbSubscription != null) return;

			_dbSubscription = (_dbService as FirebaseUsersRepository)!.SubscribeToUserChanges()
				.Subscribe(item =>
				{
					//Update UI on main thread
					//Shell.Current.Dispatcher.Dispatch(() =>
					MainThread.BeginInvokeOnMainThread(() =>
					{
						if (item.EventType == FirebaseEventType.InsertOrUpdate)
						{
							AddOrUpdateUser(item.Object);
						}
						else if (item.EventType == FirebaseEventType.Delete)
						{
							// משתמשים ב-Key למחיקה בטוחה
							RemoveUser(item.Key);
						}
						//FillUsersList();
					});
				},
				ex => _appLogger.LogDebug($"Error: {ex.Message}"));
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
			//bool confirm = await Shell.Current.DisplayAlert("Firebase App", "Remove User?", "Yes","No");
			var item = _allUsers.Where(u => u.Id == userId).FirstOrDefault();
			if (item != null)
			{
				_allUsers.Remove(item);
			}
		}

		private void CancelDbSubscription()
		{
			_dbSubscription?.Dispose();
			_dbSubscription = null;
		}

		internal void OnAppearing()
		{
			//GetAllUsersCommand?.Execute(null); //Load userslist from db
			SubscribeToDbUpdates(); //Subscribe to db updates
		}

		internal void OnDisappearing()
		{
			CancelDbSubscription();
		}
	}
}
