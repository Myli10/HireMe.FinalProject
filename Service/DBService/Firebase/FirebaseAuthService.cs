using Firebase.Auth;
using Firebase.Auth.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.Service.DBService.Firebase
{
	internal class FirebaseAuthService : IAuthService
	{
		private FirebaseAuthClient? _authClient;

		public FirebaseAuthService()
		{
			// Initialize Firebase Authentication Client
			var config = new FirebaseAuthConfig()
			{
				ApiKey = "AIzaSyBfuUKAoRD0bMJvqgh8sxV5DuOAgSMjIp4",
				AuthDomain = "big17datafb.firebaseapp.com",
				Providers = new FirebaseAuthProvider[]
					{
						new EmailProvider()
					},
				//UserRepository = new FileUserRepository("AppCurrentUser") //Save login status localy
			};
			_authClient = new FirebaseAuthClient(config);
		}

		public async Task<string> SignIn(string userEmail, string userPassword)
		{
			string errorMessage = string.Empty;
			try
			{
				await _authClient!.SignInWithEmailAndPasswordAsync(userEmail, userPassword);
				return _authClient.User.Info.Uid;
			}
			catch (FirebaseAuthException ex)
			{
				if (ex.Message.Contains("INVALID_LOGIN_CREDENTIALS"))
				{
					errorMessage = "Incorrect email or password!"; //"אימייל או סיסמה אינם נכונים";
				}
				else
				{
					errorMessage = "Unknown exception!";
				}
				throw new Exception(errorMessage);
			}
			catch (Exception ex)
			{
				throw new Exception($"FirebaseAuthService failed! " + ex.Message);
			}

		}
		public Task<object> CreateAuth(string email, string password)
		{
			throw new NotImplementedException();
		}

		public Task<bool> RemoveAuth(string userId)
		{
			throw new NotImplementedException();
		}

		
	}
}
