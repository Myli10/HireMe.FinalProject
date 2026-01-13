using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Firebase.Auth;
using FirebaseWorkout.Model;
using FirebaseWorkout.Service;
using FirebaseWorkout.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.ViewModels
{
	public partial class SignUpViewModel:ObservableObject
	{
		private AppUser? newUser;
		private readonly IDBAccessService _dbService;
		public INavigation Navigation { get; set; }

		[ObservableProperty]
		private bool _isBusy;

		[ObservableProperty]
		private string _email;

		[ObservableProperty]
		private string _username;

		[ObservableProperty]
		private string _password;

		public SignUpViewModel(IDBAccessService dbService) 
		{
			_isBusy = false;
			_dbService = dbService;
		}

		[RelayCommand]
		private async Task SignUp()
		{
			IsBusy = true;
			string? userId = await _dbService.CreateUserAuth(Email!, Password!);
			
			if (userId != null) //Create Auth Success
			{
				RegisterUserInDB(userId);				
			}
			else
			{
				IsBusy = false;
				//Toast.MakeText(this, "SignIn Process failed", ToastLength.Short).Show();
			}	
		}

		private async void RegisterUserInDB(string userId)
		{
			newUser = new AppUser()
			{
				Id = userId,
				FirstName = Username!,
				UserEmail = Email,
				RegDate = DateTime.Now.ToShortDateString(),
				UBDate = DateTime.Now.ToShortDateString()
			};

			var result = await (_dbService as FirebaseRealtimeService)!.RegisterAppUser(newUser);

			if (result) //Create user in Realtime DB success
			{
				IsBusy = false;
				//Log.Debug(TAG, $"Realtime create user success: {Email}");
				//Set CurrentUser
				(App.Current as App)!.CurrentUser = newUser;
				Application.Current!.Windows[0].Page = new AppShell();
			}
			else
			{
				IsBusy = false;
				//Toast.MakeText(this, "SignIn Process failed", ToastLength.Short).Show();
				Username = "Register failed";
			}
		}
	}
}
