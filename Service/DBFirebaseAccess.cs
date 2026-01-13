using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.Service
{
	public class DBFirebaseAccess : IDatabaseAccessService
	{
		public async Task SignIn(string email, string password)
		{
			
		}

		Task<object> IDatabaseAccessService.SignIn(string email, string password)
		{
			throw new NotImplementedException();
		}
	}
}
