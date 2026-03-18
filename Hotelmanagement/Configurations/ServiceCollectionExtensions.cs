using Hotelmanagement.Application.Services.Implementation;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Domain.Repositories;
using Hotelmanagement.Domain.Repositories.Hotels;
using Hotelmanagement.Domain.Repositories.Users;
using Hotelmanagement.Infrastructure.Repositories;
using Hotelmanagement.Infrastructure.Repositories.Hotels;
using Hotelmanagement.Infrastructure.Repositories.Users;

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
            services.AddScoped<IUserPasswordHistoryRepository, UserPasswordHistoryRepository>();

            services.AddScoped<IHotelRepository, HotelRepository>();
            services.AddScoped<IRoomCategoryRepository, RoomCategoryRepository>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IReservationRepository, ReservationRepository>();

                       

            #endregion


            #region Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IEmailService, EmailService>();
            
            services.AddScoped<IHotelService, HotelService>();
            services.AddScoped<IRoomCategoryService, RoomCategoryService>();
            services.AddScoped<IRoomService, RoomService>();
            services.AddScoped<IReservationService, ReservationService>();


            //services.AddTransient<IMasterDataService, MasterDataService>();
            //services.AddTransient<IReportService, ReportService>();

            //services.AddTransient<IPerformanceService, PerformanceService>();
            //services.AddTransient<IDashboardService, DashboardService>();

            #endregion


            return services;
        }
    }
}
