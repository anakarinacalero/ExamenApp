using Blazored.LocalStorage;
using Examen.Models.Entities;
using Examen.Web;
using Examen.Web.Configuration;
using Examen.Web.Services;
using Examen.Web.Services.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddMudServices();
builder.Services.AddScoped<TokenStore>();
builder.Services.AddScoped<AuthTokenHandler>();
builder.Services.AddScoped(sp =>
{
    var tokenHandler = sp.GetRequiredService<AuthTokenHandler>();
    tokenHandler.InnerHandler = new HttpClientHandler();
    return new HttpClient(tokenHandler)
    {
        BaseAddress = new Uri("https://localhost:5001")
    };
});

builder.Services.AddAuthorizationCore();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<ExamenAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(
    sp => sp.GetRequiredService<ExamenAuthStateProvider>());

builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICompetencyService, CompetencyService>();
builder.Services.AddScoped<ExamState>();
builder.Services.AddScoped<IExamService, ExamService>();
builder.Services.AddScoped<IResultService, ResultService>();
builder.Services.AddScoped<IApplicantService, ApplicantService>();

await builder.Build().RunAsync();
