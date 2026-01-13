using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Firebase.Auth;
using FirebaseWorkout.Model;
using FirebaseWorkout.Service;
using FirebaseWorkout.Views;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.ViewModels
{
	public partial class SignInViewModel : ObservableObject
	{
		private readonly Page _page;
		private readonly IDBAccessService _dbService;
		public INavigation Navigation { get; set; }

		//public string Name => "Wellcome " + _authClient.User?.Info?.DisplayName!;
		public string Name => "Wellcome stranger";

		[ObservableProperty]
		private bool _isBusy;

		[ObservableProperty]
		private string _email;

		[ObservableProperty]
		private string _password;

		public SignInViewModel(SignUpView view, IDBAccessService dbService)
		{
			_page = view;
			_isBusy = false;
			_dbService = dbService;
		}

		[RelayCommand]
		private async void SignIn()
		{
			//Show Progress Bar
			IsBusy = true;
			string? userAuthID = await _dbService.SignIn(Email!, Password!);
			if (userAuthID != null) //SignIn Success
			{
				//Log.Debug(TAG, $"Firebase Auth SignIn success: {Email}");
				GetCurrentUserFromDB(userAuthID);
			}
			else
			{
				IsBusy = false;
				//Toast.MakeText(this, "SignIn Process failed", ToastLength.Short).Show();
			}

			//try
			//{
			//	await _authClient.SignInWithEmailAndPasswordAsync(Email, Password);

			//	//Set CurrentUser
			//	(App.Current as App)!.CurrentUser = new AppUser()
			//	{
			//		Id = _authClient.User.Info.Uid,
			//		FirstName = _authClient.User.Info.DisplayName,
			//		UserEmail = _authClient.User.Info.Email				
			//	};

			//	Application.Current!.Windows[0].Page = new AppShell();
			//}
			//catch (Exception ex)
			//{

			//	var errorMsg = ex.Message;
			//}

		}

		[RelayCommand]
		private async Task NavigateToSignUp()
		{
			try
			{
				await Navigation!.PushAsync(_page);
			}
			catch (Exception ex)
			{
				//var message = ex.Message;
			}
		}

		private async void GetCurrentUserFromDB(string userId)
		{
			//Get user details from DB
			//var user = await _dbService.GetUserData(userId);

			//Hide Progress Bar
			IsBusy = false;

			//Set CurrentUser
			(App.Current as App)!.CurrentUser = new AppUser()
			{
				Id = userId,
				FirstName = "TmpUser",
				UserEmail = Email
			};

			//Navigate to Main Page
			Application.Current!.Windows[0].Page = new AppShell();
		}
	}
}
