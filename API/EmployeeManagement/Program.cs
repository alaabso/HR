using EmployeeManagement.Controllers;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          //policy.WithOrigins("http://localhost:3000",
                            //                "https://localhost:3000")
                            policy.WithOrigins("http://hr.dahabtechnology.com",
                                                "https://hr.dahabtechnology.com",
                                                "http://localhost:3000",
                                                "https://localhost:3000")
                          .AllowAnyMethod().AllowAnyHeader();
                      });
});
//builder.Services.AddCors(
//    c =>
//    {
//        c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
//    });
builder.Services.AddDbContext<HRDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("HRConnection")));
builder.Services.AddScoped<ITitles, TitlesRepository>();
builder.Services.AddScoped<IJob,JobsRepository>();
builder.Services.AddScoped<IEmployee, EmployeeRepository>();
builder.Services.AddScoped<IPosition, PositionsRepository>();
builder.Services.AddScoped<IDepartment, DepartmentRepository>();
builder.Services.AddScoped<Ibuilding, BuildingRepository>();
builder.Services.AddScoped<IProfileBasic, ProfileRepository>();
builder.Services.AddScoped<ILeaveRepository, LeavesRepository>();
builder.Services.AddScoped<ILeaveSummaryRepository, LeaveSummaryRepository>();
//builder.WebHost.UseUrls("https://192.168.1.172", "http://192.168.1.172");

var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//app.UseCors(policy => policy.WithOrigins("https://hr.dahabtechnology.com").AllowAnyMethod().AllowAnyHeader());

app.UseStaticFiles();// For the wwwroot folder

/*app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
            Path.Combine(Directory.GetCurrentDirectory(), "Documents")),
    RequestPath = "/Documents"
});*/

app.UseRouting();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllers();

app.Run();
