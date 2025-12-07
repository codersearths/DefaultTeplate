using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.Data.Common;
using System.Text;
using System.Text.Json;
using WebApplication1.Helpers;
using WebApplication1.Interfacess;
using WebApplication1.Models;
using WebApplication1.Pages;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);



//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//    .AddCookie(options =>
//    {
//        options.LoginPath = "/Login";
//        options.AccessDeniedPath = "/Unauthorise";
//        options.Cookie.Name = "MyAuthCookie";
//        options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // Cookie expiration
//        options.SlidingExpiration = true; // Extend if active
//    });


// ==========================
// JWT Authentication
// ==========================
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var jwtKey = jwtSettings["Key"] ?? throw new ArgumentNullException("Jwt:Key", "JWT Key missing");
var audiences = jwtSettings.GetSection("Audience").Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudiences = audiences,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            context.NoResult();
            context.HttpContext.Items["AuthError"] = "Unauthorized";
            return Task.CompletedTask;
        },

        OnChallenge = async context =>
        {
            context.HandleResponse();
            var message = "Unauthorized";
            if (context.HttpContext.Items.ContainsKey("AuthError"))
            {
                message = context?.HttpContext?.Items?["AuthError"]?.ToString();
            }
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    status = 401,
                    message = message
                }));
            }
        }
    };


});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RefreshPolicy", policy =>
    {
        policy.RequireAssertion(_ => true);
    });
});



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpClient();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// ==========================
// Database connection 
// ==========================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(connectionString));

DbProviderFactories.RegisterFactory("Microsoft.Data.SqlClient", Microsoft.Data.SqlClient.SqlClientFactory.Instance);
builder.Services.AddSingleton<DbProviderFactory>(Microsoft.Data.SqlClient.SqlClientFactory.Instance);




//Services
//builder.Services.AddSingleton<IDistributedCache, MemoryDistributedCache>();

builder.Services.AddScoped<IEmplyee, EmplyeeServices>();
builder.Services.AddScoped<IUserManagement, UserManagementService>();
builder.Services.AddScoped<IUserAuthorizationService, UserAuthorizationService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokensService>();
builder.Services.AddScoped<IAuthorizedString, AuthorizedStringService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

builder.Services.AddScoped<IUtility, UtilityServices>();
builder.Services.AddScoped<IPackageMaster, PackageMasterServices>();
builder.Services.AddScoped<IOrgRegistration, RegistrationMasterServices>();
builder.Services.AddScoped<ISupportMaster, SupportMasterServices>();
builder.Services.AddScoped<IOrg_Member, Org_MemberMasterServices>();
builder.Services.AddScoped<StoredProcExecutor>();
builder.Services.AddScoped<IDashboard, DashboardServices>();
builder.Services.Configure<ScheduleSettings>(builder.Configuration.GetSection("ScheduleSettings"));
builder.Services.AddHostedService<AutoScheduleService>();
builder.Services.AddScoped<ILog, LogService>();
builder.Services.AddScoped<RecaptchaServices>();
// Session
// ==========================
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8); // session timeout 30 mins
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.MaxAge = TimeSpan.FromHours(8);
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddSignalR();


// Controllers + RazorPages
// ==========================
builder.Services.AddControllers();
builder.Services.AddRazorPages();


builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = long.MaxValue; // No limit at all
});

builder.Services.Configure<IISServerOptions>(option => {
    option.MaxRequestBodySize = long.MaxValue;
});
// Disable ASP.NET Core form limits
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = long.MaxValue; // No limit
});

// Swagger

builder.Services.AddSwaggerGen();

var app = builder.Build();

// ==========================
// DB Health Check
// ==========================
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    //try
    //{
    //    bool canConnect = await dbContext.Database.CanConnectAsync();
    //    Console.WriteLine("DB Connected: " + canConnect);
    //}
    //catch (Exception ex)
    //{
    //    Console.WriteLine("SQL ERROR: " + ex.Message);
    //}
    if (await dbContext.Database.CanConnectAsync())
        Console.WriteLine("✅ Database connection is working.");
    else
        Console.WriteLine("❌ Database connection failed.");
}

// ==========================
// HTTP pipeline
// ==========================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        c.RoutePrefix = "swagger";
    });
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseStaticFiles(); // default wwwroot
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();



// Static Files
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "DataJs")),
    RequestPath = "/DataJs"
});



// ==========================
// GLOBAL API REQUEST & ERROR LOGGER
// ==========================
app.Use(async (context, next) =>
{
    try
    {
        var path = context.Request.Path;
        var method = context.Request.Method;
        var size = context.Request.ContentLength ?? 0;

        Console.WriteLine($"➡️  [{method}] {path} | Size: {size} bytes");

        await next(); // pass to next middleware

        Console.WriteLine($"✅  [{method}] {path} | Response: {context.Response.StatusCode}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌  [{context.Request.Method}] {context.Request.Path}");
        Console.WriteLine($"   Error: {ex.Message}");
        Console.WriteLine($"   Stack: {ex.StackTrace}");
        throw; // rethrow so default handlers still work
    }
});
//custom recaptcha middleware
app.UseMiddleware<RecaptchaMiddleware>();


app.MapControllers();
app.MapRazorPages();
app.MapGet("/api/test", () => new { Message = "API is working!" }).WithName("TestAPI").WithTags("Test");

// ✅ Fallback for Razor Pages Dashboard
app.MapFallbackToPage("/Login");

app.Run();
