using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using FirebaseWorkout.Service;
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
                });

            builder.Services.AddSingleton(new FirebaseAuthClient(new FirebaseAuthConfig()
            {
                    ApiKey= "AIzaSyBfuUKAoRD0bMJvqgh8sxV5DuOAgSMjIp4",
                    AuthDomain= "big17datafb.firebaseapp.com",
                    Providers = new FirebaseAuthProvider[]
                    {
                        new EmailProvider()
					},
                    UserRepository = new FileUserRepository("AppCurrentUser")
			}));

			// Register Views and ViewModels for Dependency Injection
			builder.Services.AddSingleton<Views.SignInView>();
            builder.Services.AddTransient<ViewModels.SignInViewModel>();
			builder.Services.AddSingleton<Views.SignUpView>();
			builder.Services.AddTransient<ViewModels.SignUpViewModel>();        
            builder.Services.AddSingleton<Views.MainPageView>();
            builder.Services.AddTransient<ViewModels.MainPageViewModel>();
			builder.Services.AddSingleton<IAlertService, AlertService>();

#if DEBUG
			builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
