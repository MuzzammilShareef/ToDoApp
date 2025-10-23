using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ToDoApp.Data;
using ToDoApp.Interface;
using ToDoApp.Services;

namespace ToDoApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddScoped<IListTBLsService, ListTBLService>();
            builder.Services.AddScoped<IUserAccountService, UserAccountService>();

            // Configure CORS Policy
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AngularAppPolicy", policy =>
                {
                    policy.WithOrigins("http://localhost:4200") // Your Angular app URL
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials(); // Required for JWT authentication
                });
            });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // Swagger Configuration with JWT
            builder.Services.AddSwaggerGen(options =>
            {
                var jwtSecurityScheme = new OpenApiSecurityScheme
                {
                    BearerFormat = "JWT",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme,
                    Description = "Enter your JWT Access Token",
                    Reference = new OpenApiReference
                    {
                        Id = JwtBearerDefaults.AuthenticationScheme,
                        Type = ReferenceType.SecurityScheme
                    }
                };

                options.AddSecurityDefinition("Bearer", jwtSecurityScheme);
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    { jwtSecurityScheme, Array.Empty<string>() }
                });
            });

            // Identity Configuration
            builder.Services.AddIdentity<IdentityUser, IdentityRole>()
                .AddEntityFrameworkStores<TaskToDoContext>()
                .AddDefaultTokenProviders();

            // JWT Service
            builder.Services.AddScoped<JwtService>();

            // JWT Authentication Configuration
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = builder.Configuration["JwtConfig:Issuer"],
                    ValidAudience = builder.Configuration["JwtConfig:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["JwtConfig:Key"]!)
                    ),
                    RoleClaimType = "roles",
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                };
            });

            builder.Services.AddAuthorization();

            // Add DbContext with connection string
            builder.Services.AddDbContext<TaskToDoContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("TaskToDoDatabase"))
            );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // CRITICAL: Middleware order is important!
            // 1. Routing must come first
            app.UseRouting();

            // 2. CORS must come BEFORE Authentication and Authorization
            app.UseCors("AngularAppPolicy");

            // 3. Authentication (validates JWT token)
            app.UseAuthentication();

            // 4. Authorization (checks permissions)
            app.UseAuthorization();

            // 5. Map controllers
            app.MapControllers();

            // Optional: Seed initial data
            // DataSeeder.SeedUsers(app.Services);

            app.Run();
        }
    }
}
