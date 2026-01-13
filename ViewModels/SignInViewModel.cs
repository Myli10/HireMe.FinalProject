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
	public partial class SignInViewModel : ObservableObject
	{		
		private readonly Page _page;
		private readonly FirebaseAuthClient _authClient;
		public INavigation Navigation { get; set; }

		//public string Name => "Wellcome " + _authClient.User?.Info?.DisplayName!;
		public string Name => "Wellcome stranger";


		[ObservableProperty]
		private string _email;

		[ObservableProperty]
		private string _password;

		public SignInViewModel(SignUpView view, FirebaseAuthClient client) 
		{ 			
			_page = view;
			_authClient = client;			
		}

		[RelayCommand]
		private async Task SignIn()
		{
			try
			{
				await _authClient.SignInWithEmailAndPasswordAsync(Email, Password);

				//Set CurrentUser
				(App.Current as App)!.CurrentUser = new Model.User()
				{
					Id = _authClient.User.Info.Uid,
					FirstName = _authClient.User.Info.DisplayName,
					UserEmail = _authClient.User.Info.Email				
				};
					
				Application.Current!.Windows[0].Page = new AppShell();
			}
			catch (Exception ex)
			{
				 
				var errorMsg = ex.Message;
			}
			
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
	}
}
