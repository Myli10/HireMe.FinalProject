using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Firebase.Auth;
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
		private readonly FirebaseAuthClient _authClient;
		public INavigation Navigation { get; set; }

		[ObservableProperty]
		private string _email;

		[ObservableProperty]
		private string _username;

		[ObservableProperty]
		private string _password;

		public SignUpViewModel(FirebaseAuthClient client) 
		{
			_authClient = client;
		}

		[RelayCommand]
		private async Task SignUp()
		{	
			await _authClient.CreateUserWithEmailAndPasswordAsync(Email, Password, Username);

			//await Navigation!.PopAsync();
			//Set CurrentUser
			(App.Current as App)!.CurrentUser = new Model.User()
			{
				Id = _authClient.User.Info.Uid,
				FirstName = _authClient.User.Info.DisplayName,
				UserEmail = _authClient.User.Info.Email
			};

			Application.Current!.Windows[0].Page = new AppShell();
		}		
	}
}
