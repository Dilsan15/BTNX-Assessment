using BTNX_Assesment.Components;
using BTNX_Assesment.Services;
using BTNX_Assesment.Models;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();

builder.Services.AddSingleton<PersonService>();

var apiClientBuilder = builder.Services.AddHttpClient("Api");
if (builder.Environment.IsDevelopment())
{
    apiClientBuilder.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Map API endpoints
var apiGroup = app.MapGroup("/api/people");

apiGroup.MapGet("/", (PersonService service) =>
{
    return Results.Ok(service.GetAllPeople());
})
.WithName("GetAllPeople");

apiGroup.MapGet("/{id}", (int id, PersonService service) =>
{
    var person = service.GetPersonById(id);
    if (person == null)
        return Results.NotFound($"Person with ID {id} not found.");
    return Results.Ok(person);
})
.WithName("GetPersonById");

apiGroup.MapPost("/", (Person person, PersonService service) =>
{
    var createdPerson = service.CreatePerson(person);
    return Results.Created($"/api/people/{createdPerson.Id}", createdPerson);
})
.WithName("CreatePerson");

apiGroup.MapPut("/{id}", (int id, Person person, PersonService service) =>
{
    var success = service.UpdatePerson(id, person);
    if (!success)
        return Results.NotFound($"Person with ID {id} not found.");
    return Results.Ok(service.GetPersonById(id));
})
.WithName("UpdatePerson");

app.Run();
