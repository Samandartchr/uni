//add sources(ex: using System)
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text.Json;
using Google.Cloud.Firestore;
using Google.Cloud.Firestore.V1;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2;
using Infrastructure.UserRepo;
using Infrastructure.PostRepo;

//create a builder
var builder = WebApplication.CreateBuilder(args);

//add custom services(DB, firebase, etc.)
var jsonContent = File.ReadAllText("secret.json");
using var jsonDoc = JsonDocument.Parse(jsonContent);
var firebaseProjectId = jsonDoc.RootElement.GetProperty("project_id").GetString();
var cred = GoogleCredential.FromFile("secret.json");
if (FirebaseApp.DefaultInstance == null)
{
    FirebaseApp.Create(new AppOptions()
    {
        Credential = cred,
        ProjectId = firebaseProjectId 
    }); 
}
var firestoreBuilder = new FirestoreClientBuilder { Credential = cred };
var firestoreClient = firestoreBuilder.Build();
builder.Services.AddSingleton(FirebaseAuth.DefaultInstance);
builder.Services.AddSingleton(_ => FirestoreDb.Create(firebaseProjectId, firestoreClient));

builder.Services.AddScoped<UserRepo>();
builder.Services.AddScoped<PostRepo>();

// Add built in services
builder.Services.AddControllers();
builder.Services.AddCors(o => o.AddPolicy("AllowFrontend", p =>
    p.AllowAnyOrigin()
     .AllowAnyHeader()
     .AllowAnyMethod()));
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://securetoken.google.com/uniconnect-ayu";
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidIssuer = "https://securetoken.google.com/uniconnect-ayu",
            ValidateAudience = true,
            ValidAudience = "uniconnect-ayu",
            ValidateLifetime = true
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();

//build the app
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
var app = builder.Build();

//configure the app
app.UseDeveloperExceptionPage();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/ping", () => "ok");
app.MapControllers();

//run the app
app.Run();
