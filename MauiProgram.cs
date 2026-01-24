using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using FirebaseWorkout.Service;
using FirebaseWorkout.Service.DBService.Firebase;
using Microsoft.Extensions.Logging;

namespace FirebaseWorkout
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold"); 
					fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
				});

            //builder.Services.AddSingleton(new FirebaseAuthClient(new FirebaseAuthConfig()
            //{
            //    ApiKey = "AIzaSyBfuUKAoRD0bMJvqgh8sxV5DuOAgSMjIp4",
            //    AuthDomain = "big17datafb.firebaseapp.com",
            //    Providers = new FirebaseAuthProvider[]
            //        {
            //            new EmailProvider()
            //        },
            //    UserRepository = new FileUserRepository("AppCurrentUser")
            //}));

            #region Dependency Injection for Views, ViewModels and Services
            builder.RegisterViews()
                   .RegisterViewModels()
                   .RegisterServices();
			#endregion

#if DEBUG
			builder.Logging.AddDebug();
#endif

            return builder.Build();
        }

        public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
        {
            // Register ViewModels for Dependency Injection           
            builder.Services.AddSingleton<Views.SignInView>();
            builder.Services.AddSingleton<Views.SignUpView>();
            builder.Services.AddSingleton<Views.MainPageView>();
            return builder;
        }
        public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
        {
            // Register ViewModels for Dependency Injection           
            builder.Services.AddTransient<ViewModels.SignInViewModel>();
            builder.Services.AddTransient<ViewModels.SignUpViewModel>();
            builder.Services.AddTransient<ViewModels.MainPageViewModel>();
            return builder;
        }
        public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<IAppLogger,LogService>();
            builder.Services.AddSingleton<IAlertService, AlertService>();
            builder.Services.AddSingleton<IDBAccessService,FirebaseRealtimeService>();
            return builder;
        }
    }
}
