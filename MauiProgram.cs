using UmverSchoolApp.Services;

namespace UmverSchoolApp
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
                });

            builder.Services.AddSingleton<ApiService>();
            builder.Services.AddTransient<Views.LoginPage>();
            builder.Services.AddTransient<Views.ChoferRegistroPage>();
            // builder.Services.AddTransient<Views.ChoferGpsPage>();
            builder.Services.AddTransient<Views.AlumnoRegistroPage>();
            // builder.Services.AddTransient<Views.AlumnoEsperaPage>();
            builder.Services.AddTransient<Views.AlumnoTrackingPage>();

            return builder.Build();
        }
    }
}