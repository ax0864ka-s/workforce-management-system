using Informatics.TimeStampingProgram.Contexts;
using Informatics.TimeStampingProgram.Interfaces;
using Informatics.TimeStampingProgram.Pages;
using Informatics.TimeStampingProgram.Services;
using Informatics.TimeStampingProgram.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Informatics.TimeStampingProgram;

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

		var assembly = Assembly.GetExecutingAssembly();
		string appsettingsFileName = "Informatics.TimeStampingProgram.appsettings.json";
		using (var stream = assembly.GetManifestResourceStream(appsettingsFileName))
        {
            if (stream != null)
            {
                builder.Configuration.AddJsonStream(stream);
            }
            else
            {
                throw new FileNotFoundException($"Embedded resource '{appsettingsFileName}' not found.");
            }
        }

        //Add database context to the service container,
        //default connection string is EmployeeDatabase:
        builder.Services.AddDbContext<CompanyContext>(options =>
		{
			var connectionString = builder.Configuration.GetConnectionString("EmployeeDatabase");
			options.UseSqlServer(connectionString);
        });

		builder.Services.AddScoped<IEmployeeService, EmployeeService>();
        builder.Services.AddScoped<IWorkRecordService, WorkRecordService>();
		builder.Services.AddScoped<IWorkShiftService, WorkShiftService>();

        builder.Services.AddSingleton<StartViewModel>();
		builder.Services.AddTransient<EmployeesViewModel>();
		builder.Services.AddTransient<EmployeeDetailsViewModel>();
		builder.Services.AddTransient<EmployeeCalendarViewModel>();
		builder.Services.AddTransient<WorkShiftsViewModel>();
		builder.Services.AddTransient<AdminWorkRecordsViewModel>();


        builder.Services.AddSingleton<StartPage>();
        builder.Services.AddTransient<EmployeesPage>();
        builder.Services.AddTransient<EmployeeDetailsPage>();
		builder.Services.AddTransient<EmployeeCalendarPage>();
		builder.Services.AddTransient<WorkShiftsPage>();
		builder.Services.AddTransient<WorkRecordsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
