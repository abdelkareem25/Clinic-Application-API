
using ClinicApplication.Contexts;
using ClinicApplication.Exceptions;
using ClinicApplication.Profiles;
using ClinicApplication.Repositores.Classes;
using ClinicApplication.Repositores.Interfaces;
using ClinicApplication.Services.Classes;
using ClinicApplication.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicApplication
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            #region Services
            builder.Services.AddControllers();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                );
            });
            builder.Services.AddAutoMapper(options =>
            {
                options.AddProfile(new MappingProfile());
            });
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();
           
            #endregion

            #region MiddleWares
            var app = builder.Build();
            await app.MigrationAndSeedAsync();
            // Configure the HTTP request pipeline.
            app.UseExceptionHandler();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers(); 
            #endregion

            app.Run();
        }
    }
}
