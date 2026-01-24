using FirebaseWorkout.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.Service.DBService.Firebase
{
	public class FirebaseUsersRepository : IUsersRepository
	{
		private IAuthService _authService;		
		private IAppLogger _appLogger;
		private FirebaseRealtimeService _firebaseRealtimeService;

		public FirebaseUsersRepository(IAuthService authService, 
										FirebaseRealtimeService firebaseRealtimeService,
										IAppLogger appLogger)
		{
			_authService = authService;
			_firebaseRealtimeService = firebaseRealtimeService;
			_appLogger = appLogger;
		}

		public string CreateAsync(AppUser appUser)
		{
			throw new NotImplementedException();
		}

		public void DeleteAsync(AppUser appUser)
		{
			throw new NotImplementedException();
		}

		public List<AppUser> GetAllAsync()
		{
			throw new NotImplementedException();
		}

		public AppUser GetByIdAsync(string id)
		{
			throw new NotImplementedException();
		}

		public void UpdateAsync(AppUser appUser)
		{
			throw new NotImplementedException();
		}
	}
}
