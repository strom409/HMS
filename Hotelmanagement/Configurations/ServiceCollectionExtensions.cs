using Hotelmanagement.Application.Services.Implementation;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Domain.Repositories;
using Hotelmanagement.Infrastructure.Repositories;
using HRMS.DAL.Services.Implementation;

namespace Hotelmanagement.Configurations
{
    /// <summary>
    /// Repository and Service collection
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// config services and Repositories 
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
        {
            #region Repository
            //services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IReservationRepository, ReservationRepository>();



            #endregion


            #region Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IReservationService, ReservationService>();
            services.AddTransient<IEmailService, EmailService>();

            //services.AddTransient<IMasterDataService, MasterDataService>();
            //services.AddTransient<IReportService, ReportService>();

            //services.AddTransient<IPerformanceService, PerformanceService>();
            //services.AddTransient<IDashboardService, DashboardService>();

            #endregion


            return services;
        }
    }
}
