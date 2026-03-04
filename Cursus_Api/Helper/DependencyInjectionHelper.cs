using Cursus.Repositories;
using Cursus.Repositories.Interfaces;
using Cursus.Repositories.Services;
using Cursus_Business.Common;
using Cursus_Business.Service.Implements;
using Cursus_Business.Service.Interfaces;
using Cursus_Bussiness.Service.Implements;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Repositories.Implements;
using Cursus_Data.Repositories.Interfaces;
using System.Configuration;

namespace Cursus_API.Helper
{
    public static class DependencyInjectionHelper
    {
        public static IServiceCollection AddServicesConfiguration(this IServiceCollection services)
        {

            services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
            services.AddTransient<IAccountService, AccountService>();
            services.AddTransient<IAccountRepo, AccountRepo>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddTransient<IFirebaseService, FirebaseService>();
            services.AddTransient<ICourseRepo, CourseRepo>();
            services.AddTransient<ICourseService, CourseService>();
            services.AddTransient<IChatRepository, ChatRepository>();
            services.AddTransient<ICategoriesRepo, CategoriesRepo>();
            services.AddTransient<ICartRepo, CartRepo>();
            services.AddTransient<ICartService, CartService>();
            services.AddTransient<IOrderDetailRepo, OrderDetailRepo>();
            services.AddTransient<IOrderDetailService, OrderDetailService>();
            services.AddTransient<IOrderRepo, OrderRepo>();
            services.AddTransient<IOrderService, OrderService>();
            services.AddTransient<IOrderProcessingService, OrderProcessingService>();
            services.AddTransient<IPaymentRepo, PaymentRepo>();
            services.AddTransient<IPaymentService, PaymentService>();
            services.AddTransient<ICategoriesService, CategoriesService>();
            services.AddTransient<IReviewService, ReviewService>();
            services.AddTransient<IReviewRepo, ReviewRepo>();
            services.AddTransient<ICourseOfAccountRepo, CourseOfAccountRepo>();
            services.AddTransient<IMarkRepo, MarkRepo>();
            services.AddTransient<IMarkService, MarkService>();
            services.AddTransient<IResponseRepo, ResponseRepo>();
            services.AddTransient<IResponseService, ResponseService>();
            services.AddControllers();

            services.AddFirebaseServices();


            return services;
        }
    }
}
