using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FinLightSA.Services;
using FinLightSA.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Configure app settings configuration
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS for mobile and web clients
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMobileAndWeb",
        policy =>
        {
            policy.WithOrigins(
                "http://localhost:3000",      // React dev
                "http://localhost:19006",     // Expo web
                "exp://localhost:19000"       // Expo mobile
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
        });
});

// JWT Authentication (Supabase JWT)
var jwtSecret = builder.Configuration["Supabase:JwtSecret"] 
    ?? throw new InvalidOperationException("Supabase JWT secret not configured");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Register Supabase service as Singleton (one instance for the app)
builder.Services.AddSingleton<ISupabaseService, SupabaseService>();

// ✅ Register HttpClient for AuthService
builder.Services.AddHttpClient<IAuthService, AuthService>();

// Register application services
builder.Services.AddScoped<IBusinessService, BusinessService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ITaxRateService, TaxRateService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IBankService, BankService>();
builder.Services.AddScoped<IAICategoryService, AICategoryService>();
builder.Services.AddScoped<IAIFeedbackService, AIFeedbackService>();
builder.Services.AddScoped<IOCRService, OCRService>();
builder.Services.AddScoped<IStorageService, StorageService>();
builder.Services.AddScoped<IAuditService, AuditService>();

// ✅ Register HttpClient for StitchService
builder.Services.AddHttpClient<IStitchService, StitchService>();

// HttpClient for AI service
builder.Services.AddHttpClient<IAICategoryService, AICategoryService>(client =>
{
    var aiEndpoint = builder.Configuration["AI:EndpointUrl"] ?? "http://localhost:8000";
    client.BaseAddress = new Uri(aiEndpoint);
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddScoped<IChartOfAccountService, ChartOfAccountService>();
builder.Services.AddScoped<IJournalEntryService, JournalEntryService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
    // Add root redirect to Swagger
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.UseHttpsRedirection();
app.UseCors("AllowMobileAndWeb");

// Custom error handling (can be first)
app.UseMiddleware<ErrorHandlingMiddleware>();

// Authentication must come before middleware that uses User claims
app.UseAuthentication();
app.UseAuthorization();

// Now audit logging can access authenticated user
app.UseMiddleware<AuditLoggingMiddleware>();

app.MapControllers();

app.Run();