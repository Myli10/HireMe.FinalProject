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
//		
//		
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






	}
}
