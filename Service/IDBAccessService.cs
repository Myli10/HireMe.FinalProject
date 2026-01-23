using Firebase.Auth;
using FirebaseWorkout.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.Service
{
	public interface IDBAccessService
	{
		Task<AppUser?> SignIn(string userEmail, string userPassword);
		Task<string?> CreateUserAuth(string userEmail, string userPassword);
		Task<AppUser?> GetUserData(string userId);
	}
}
