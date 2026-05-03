using System.Reflection;
using System.Text;
using API.MappingProfiles;
using Application.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Infrastructure.Service;
using Hangfire;
using Infrastructure.Jobs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(Options =>
Options.UseSqlServer(builder.Configuration.GetConnectionString("con")));



// Hangfire
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(builder.Configuration.GetConnectionString("con")));

builder.Services.AddHangfireServer();

//Add Repository into Container
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IProductRepo, ProductRepository>();
builder.Services.AddScoped<ICategoryRepo, CategoryRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IcartItemRepo, CartRepository>();
builder.Services.AddScoped<IOrderRepo, OrderRepository>();
builder.Services.AddScoped<IProductReviewRepository, ProductReviewRepository>();
builder.Services.AddScoped<IDailySalesReportRepository, DailySalesRepository>();

//Add Services
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IOrderProcessingJob, OrderProcessingJob>();

// Add AutoMapper
builder.Services.AddAutoMapper( con => con.AddProfile<MappingProfile>());

// Configure settings
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

//Add Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]!;

// user into Swagger UI To Test Authenticaton 
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options=>options.TokenValidationParameters=new
                TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
             
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
                });


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token\n\nExample: Bearer abc123"
    });

   
});



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
    app.MapControllers();


app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Add Hangfire To my pipline Meddelware
app.UseHangfireServer();

// Configure Hangfire to use EmailService for background jobs
RecurringJob.AddOrUpdate<IOrderProcessingJob>(
    "process-pending-orders",
    job => job.ProcessPendingOrdersAsync(),
    Cron.Hourly());

RecurringJob.AddOrUpdate<IOrderProcessingJob>(
    "update-order-statuses",
    job => job.UpdateOrderStatusesAsync(),
    Cron.Hourly(30));


app.Run();