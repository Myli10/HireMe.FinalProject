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
				IsBusy = false;
				//Log.Debug(TAG, $"Firebase Create User Auth success: {Email}");
				//Create User Data in Realtime DB

				//Set CurrentUser
				(App.Current as App)!.CurrentUser = new AppUser()
				{
					Id = userId,
					FirstName = "TmpUser",
					UserEmail = Email
				};

				Application.Current!.Windows[0].Page = new AppShell();
			}
			else
			{
				IsBusy = false;
				//Toast.MakeText(this, "SignIn Process failed", ToastLength.Short).Show();
			}

			//await Navigation!.PopAsync();

			
		}		
	}
}
