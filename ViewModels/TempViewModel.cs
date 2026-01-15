using CommunityToolkit.Mvvm.ComponentModel;
using Firebase.Database.Streaming;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.ViewModels
{
	public class TempViewModel : ObservableObject
	{
//		// Cancel subscription to db updates when not needed
//		IDisposable? _dbSubscription;
//		private void CancelDbSubscription()
//		{
//			_dbSubscription?.Dispose();
//			_dbSubscription = null;
//		}

//		//Subscribe to db updates when page appears
//		private async Task SubscribeToDbUpdates()
//		{
//			if (_dbSubscription == null)
//			{
//				try
//				{
//					//Subscribe and get data in case create/update/delete event
//					_dbSubscription = (_dbService as FirebaseRealtimeService)!
//						.SubscribeToUserChanges().Subscribe(item =>
//						{
//							if (item != null && item.Object != null)
//							{
//								// Handle user data changes event type
//								switch (item.EventType)
//								{
//									// Handle delete event
//									case FirebaseEventType.Delete:
//										RemoveUser(item.Object.Id);
//										break;

//									// Handle insert or update event
//									case FirebaseEventType.InsertOrUpdate:
//										AddOrUpdateUser(item);
//										break;

//									default:
//										FillUsersList();
//										break;
//								}
//							}
//						});
//				}
//				catch (Exception ex)
//				{
//					var message = ex.Message;
//				}
//			}
//		}

//		private void AddOrUpdateUser(FirebaseEvent<AppUser> item)
//		{
//			AppUser newUser = new AppUser()
//			{
//				Id = item.Object.Id,
//				FirstName = item.Object.FirstName,
//				LastName = item.Object.LastName,
//				UserEmail = item.Object.UserEmail,
//				UserPassword = item.Object.UserPassword,
//				UBDate = item.Object.UBDate,
//				RegDate = item.Object.RegDate,
//				IsAdmin = item.Object.IsAdmin
//			};

//			//Check if user already exists in the list
//			var appUser = _allUsers.Where(u => u.Id == item.Object.Id).FirstOrDefault()!;
//			if (appUser != null) //User exists - update
//			{
//				appUser = newUser;
//			}
//			else //New user - add
//			{
//				_allUsers.Add(newUser);
//			}
//		}

//		private void RemoveUser(string userId)
//		{
//			var item = _allUsers.Where(u => u.Id == userId).FirstOrDefault();
//			if (item != null)
//			{
//				_allUsers.Remove(item);
//			}
//		}
//		internal void OnAppearing()
//		{
//#if ANDROID
//	//Android.Util.Log.Debug("Gradiento", "UsersList Loading");
//#endif
//			GetAllUsersCommand?.Execute(null); //Load userslist from db

//			//Make this method async!!!
//			SubscribeToDbUpdates(); //Subscribe to db updates
//		}

//		internal void OnDisappearing()
//		{
//			CancelDbSubscription();
//		}

	}
}
