
using ECommerce.Domain.Contracts;
using ECommerce.Persistence.Data.DataSeed;
using ECommerce.Persistence.Data.DbContexts;
using ECommerce.Persistence.Repositories;
using ECommerce.Services;
using ECommerce.Services.MappingProfiles;
using ECommerce.Services_Abstraction;
using ECommerce.Web.Extentions;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web
{
    public class Program
    {
        public static async void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Add Services To The Container

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreDbContext>(opt =>
            {
                opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IDataInitializer, DataInitializer>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddAutoMapper(X => X.AddProfile<ProductProfile>());
            builder.Services.AddScoped<IProductService, ProductService>();

            #endregion

            var app = builder.Build();

            #region Data Seed

            //using var Scope = app.Services.CreateScope();
            //var DbContext = Scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            //if (DbContext.Database.GetPendingMigrations().Any())
            //{
            //    DbContext.Database.Migrate();
            //}

            //// Or
            //app.MigrateDataBase();

            ////var DataInitializerService = Scope.ServiceProvider.GetRequiredService<IDataInitializer>();

            ////DataInitializerService.Initialize();

            //// Or
            //app.SeedDatabase();

            //// Or By Return WebApplication To Chain The Methods

            await app.MigrateDataBaseAsync();
            await app.SeedDatabaseAsync();

            #endregion

 
            #region Configure The HTTP requests Pipeline

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.MapControllers();

            #endregion

            await app.RunAsync();
        }
    }
}
