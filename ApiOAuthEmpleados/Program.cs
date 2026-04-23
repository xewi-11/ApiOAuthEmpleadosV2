using ApiOAuthEmpleados.Data;
using ApiOAuthEmpleados.Helpers;
using ApiOAuthEmpleados.Repositories;
using Azure.Security.KeyVault.Secrets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);




builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<HelperEmpleadoToken>();
HelperCryptography.Initialize(builder.Configuration);
//CREAMOS UNA INSTANCIA DE NUESTRO HELPER
HelperActionOAuthService helper =
    new HelperActionOAuthService(builder.Configuration);
//ESTA INSTANCIA SOLAMENTE DEBEMOS CREARLA UNA VEZ
builder.Services.AddSingleton<HelperActionOAuthService>(helper);
//HABILITAMOS LA SEGURIDAD DENTRO DE PROGRAM
builder.Services.AddAuthentication(helper.GetAuthenticationSchema())
    .AddJwtBearer(helper.GetJWtBearerOptions());

//ESTE OBJETO SOLAMNETE LO NECESITAMOS AQUI, LO DICHO RECUPERAMOS LOS VALORES Y LOS ASIGNAMOS A UNA CLASE RECUPERAMO EL SECRETOcLIENT PARA LOS SECRETOS DE KEY VAUKT

SecretClient secretClient = builder.Services.BuildServiceProvider().GetService<SecretClient>();
//accedemoas al secreto
KeyVaultSecret secret = await secretClient.GetSecretAsync("secretsqlazurejam");
builder.Services.AddAzureClients(factory =>
{
    factory.AddSecretClient(builder.Configuration.GetSection("KeyVault"));
});
// Add services to the container.
string connectionString = secret.Value;
builder.Services.AddTransient<RepositoryHospital>();
builder.Services.AddDbContext<HospitalContext>
    (options => options.UseSqlServer(connectionString));
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

}
app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", context =>
{
    context.Response.Redirect("/scalar");
    return Task.CompletedTask;
});
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
