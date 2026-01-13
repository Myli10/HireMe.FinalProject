using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.Service
{
	public interface IDatabaseAccessService
	{
		Task<object> SignIn(string email, string password);
		
	}
}
