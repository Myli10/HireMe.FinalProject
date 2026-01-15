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

		//Get AppUser from DB
		public async Task<AppUser?> GetUserData(string userId)
		{
			try
			{
				var user = await _firebaseClient!
					.Child("users")
					.Child(userId)
					.OnceSingleAsync<AppUser>();

				return user;

				//var users = await _firebaseClient
				//.Child("Users")
				//.OrderBy("Id")
				//.EqualTo(userId)
				//.OnceAsync<AppUser>();

				//	להגדיר ב-Firebase Console תחת לשונית Rules אינדקס לשדה Id:
				//			{
				//				"rules": {
				//					"Users": {
				//						".indexOn": ["Id"]
				//					}
				//				}
				//			}	
				//			
			}
			catch (FirebaseException ex)
			{
				//Logger.LogError($"GetUserData failed: {ex.Message}");
				return null;
			}
		}

		//update user data
		//update specific field if needed
		public async Task<bool> UpdateUser(AppUser user)
		{
			try
			{
				await _firebaseClient!
				.Child("Users")
				.Child(user.Id)
				.PatchAsync(new { UBDate = user.UBDate }); // מעדכן רק את השדה הזה

				return true;
			}
			catch (Exception ex)
			{
				//Log.Error(TAG, $"RealTimeDB update user fail: {ex.Message}");
				return false;
			}
			
		}

		//Add AppUser to RealtimeDB
		public async Task<bool> RegisterAppUser(AppUser appUser)
		{
			try
			{
				 await _firebaseClient!
				.Child("users")
				.Child(appUser.Id)
				.PutAsync(new AppUser()
				{
					Id = appUser.Id,
					FirstName = appUser.FirstName,
					LastName = appUser.LastName,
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

		public async Task<List<AppUser>> GetAllUserAsync()
		{
			try
			{
				var users = await _firebaseClient!
					.Child("users")
					.OnceAsync<AppUser>();

				//users - collection of Firebase objects => Convert to List<AppUser>
				return users.Select(u => new AppUser()
				{
					Id = u.Object.Id,
					FirstName = u.Object.FirstName,
					LastName = u.Object.LastName,
					UserEmail = u.Object.UserEmail,
					UserPassword = u.Object.UserPassword,
					RegDate = u.Object.RegDate,
					UBDate = u.Object.UBDate,
					IsAdmin = u.Object.IsAdmin
				}).ToList();
			}
			catch (FirebaseException ex)
			{
				//Logger.LogError($"GetAllUsers failed: {ex.Message}");
				return new List<AppUser>();
			}
		}

		public async Task<bool> DeleteAppUser(string userId)
		{
			try
			{
				var toDeleteUser = (await _firebaseClient!
					.Child("Users")
					.OnceAsync<AppUser>())
					.FirstOrDefault(u => u.Object.Id == userId);

				if (toDeleteUser != null)
				{
					await _firebaseClient!
						.Child("Users")
						.Child(toDeleteUser.Key!)
						.DeleteAsync();
					return true;
				}
				return false;
			}
			catch (FirebaseException ex)
			{
				//Logger.LogError($"DeleteAppUser failed: {ex.Message}");
				return false;
			}
		}

		// Example of a method that returns an observable stream of Firebase events
		// Get automatic updates when data changes in the Realtime Database

		public IObservable<FirebaseEvent<AppUser>> SubscribeToUserChanges()
		{
			return _firebaseClient!
				.Child("users")
				.AsObservable<AppUser>();
				//.ObserveOn(System.Reactive.Concurrency.Scheduler.Default);
		}
	}
}
