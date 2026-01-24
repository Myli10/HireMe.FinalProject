using FirebaseWorkout.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.Service.DBService
{
	public interface IUsersRepository
	{
		string CreateAsync(AppUser appUser);
		void UpdateAsync(AppUser appUser);
		void DeleteAsync(AppUser appUser);
		AppUser GetByIdAsync(string id);
		List<AppUser> GetAllAsync();
	}
}
