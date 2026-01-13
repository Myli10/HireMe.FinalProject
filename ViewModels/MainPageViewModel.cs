using CommunityToolkit.Mvvm.ComponentModel;
using FirebaseWorkout.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirebaseWorkout.ViewModels
{
	public partial class MainPageViewModel: ObservableObject
	{
		private readonly IAlertService _alertService;

		[ObservableProperty]
		private string _name;
		public MainPageViewModel(IAlertService alertService)
		{
			_alertService = alertService;
			Name = "Welcome " + (App.Current as App)!.CurrentUser?.FirstName ?? "stranger";
		}
	}
}
