using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;
using Firebase.Database.Streaming;
using FirebaseWorkout.Model;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.Service
{
	public class FirebaseRealtimeService : IDBAccessService
	{		
		private FirebaseAuthClient? _authClient;
		private FirebaseClient? _firebaseClient;
		

		public FirebaseRealtimeService()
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
				//UserRepository = new FileUserRepository("AppCurrentUser")
			};
			_authClient = new FirebaseAuthClient(config);

			// Initialize Firebase Realtime Database Client
			//_firebaseClient = new FirebaseClient("https://big17datafb-default-rtdb.europe-west1.firebasedatabase.app/",
			//	new FirebaseOptions
			//	{
			//		AuthTokenAsyncFactory = () => Task.FromResult(_authClient.User.Credential.IdToken)
			//	});
			_firebaseClient = new FirebaseClient("https://big17datafb-default-rtdb.europe-west1.firebasedatabase.app/");
		}

		public async Task<string?> SignIn(string userEmail, string userPassword)
		{
			try
			{
				await _authClient!.SignInWithEmailAndPasswordAsync(userEmail, userPassword);
				//Log.Debug(TAG, $"AppUser Auth {userEmail} SignIn success");
				return _authClient.User.Uid;
			}
			catch (FirebaseAuthException ex)
			{
				//Log.Error(TAG, $"AppUser Auth SignIn failed: {ex.Message}");
				return null; // Indicate failure
			}
			catch (Exception ex)
			{
				//Logger.LogError($"SignIn failed: {ex.Message}");
				return null;
			}
		}

		public async Task<string?> CreateUserAuth(string userEmail, string userPassword)
		{
			try
			{
				await _authClient!.CreateUserWithEmailAndPasswordAsync(userEmail, userPassword);
				//Log.Debug(TAG, $"AppUser Auth {userEmail} created successfully");
				return _authClient.User.Uid;
			}
			catch (FirebaseAuthException ex)
			{
				//Log.Error(TAG, $"Firebase Auth creation failed: {ex.Message}");
				return null; // Indicate failure
			}
			catch (Exception ex)
			{
				//Logger.LogError($"CreateUserAuth failed: {ex.Message}");
				return null;
			}
		}

		public async Task<AppUser?> GetUserData(string userId)
		{
			try
			{
				var user = await _firebaseClient!
					.Child("users")
					//.Child(userId)
					.OnceSingleAsync<AppUser>();
				return user;
			}
			catch (FirebaseException ex)
			{
				//Logger.LogError($"GetUserData failed: {ex.Message}");
				return null;
			}
		}

		public async Task<bool> RegisterAppUser(AppUser appUser)
		{
			try
			{
				var result = await _firebaseClient!
				.Child("Users")
				.PostAsync(new AppUser()
				{
					Id = appUser.Id,
					FirstName = appUser.FirstName,
					LastName = appUser.FirstName,
					UserEmail = appUser.UserEmail,
					UserPassword = appUser.UserPassword,
					RegDate = appUser.RegDate,
					UBDate = appUser.UBDate,
					IsAdmin = appUser.IsAdmin				
				});

				return true;
			}
			catch (FirebaseException ex)
			{
				//Log.Error(TAG, $"RealTimeDB create new user fail: {ex.Message}");
				return false; // Indicate failure;
			}
			catch (Exception ex)
			{
				//Logger.LogError($"RegisterAppUser failed: {ex.Message}");
				return false;
			}

		}

		public IObservable<FirebaseEvent<AppUser>> RegisterUser()
		{
			// Implementation for registering a user in Firebase Realtime Database
			return null;
		}
	}
}
