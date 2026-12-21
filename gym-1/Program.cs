using gym_1.Context;
using gym_1.Profiles;
using gym_1.Repositories.Classes;
using gym_1.Repositories.@interface;
using gym_1.Repositories.Interface;
using gym_1.Services.classes;
using gym_1.Services.interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace gym_1
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<ImembershipRepository, membershipRepository>();
            builder.Services.AddScoped<IMemberRepository, memberRepository>();

            builder.Services.AddScoped<IPlanServices, PlanService>();
            builder.Services.AddScoped<ImemberServices, memberService>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddAutoMapper(o =>
            {
                o.AddProfile(new MappingProfile());
            });
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


            var app = builder.Build();

           await app.migrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
