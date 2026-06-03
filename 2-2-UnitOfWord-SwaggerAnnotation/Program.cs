
using _3_Lab_dto.MapConfig;
using _3_Lab_dto.Repos;
using _3_Lab_dto.UnitOfWorks;

namespace _3_Lab_dto
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Allow DI for repos
            builder.Services.AddScoped<ItiContext>();
            builder.Services.AddScoped<StudentRepo>();
            builder.Services.AddScoped<DepartmentRepo>();
            builder.Services.AddScoped<IStudentRepo, StudentListRepo>();
            builder.Services.AddScoped<GenericRepo<Student>>();
            builder.Services.AddScoped<GenericRepo<Department>>();
            builder.Services.AddScoped<UnitOfWork>();

            // auto mapper
            builder.Services.AddAutoMapper(options => options.AddProfile(typeof(MapperConfig)));

            // Adding Cors // so as to be able to use the api routes outside the application (like angular)
            // >>> allowing it below 
            builder.Services.AddCors(corsOptions =>
            {
                corsOptions.AddPolicy("MyPolicy", corsOptionsBuilder =>
                {
                    corsOptionsBuilder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                // allow using swagger
                app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));
            }

            app.UseHttpsRedirection();
            app.UseCors("MyPolicy");

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
