using Amazon.CognitoIdentityProvider;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.Runtime;
using GloboClima.Configurations;
using GloboClima.Endpoints;
using GloboClima.Endpoints.Auth;
using GloboClima.Endpoints.Climas;
using GloboClima.Endpoints.Favoritos;
using GloboClima.Endpoints.Paises;
using GloboClima.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Newtonsoft.Json;
using System.Text;
using GloboClima.Shared;

var builder = WebApplication.CreateBuilder(args);

// Configuração AWS (DynamoDB)
var awsOptions = new Amazon.Extensions.NETCore.Setup.AWSOptions
{
    Credentials = new BasicAWSCredentials(
        builder.Configuration["AWS:AccessKey"],
        builder.Configuration["AWS:SecretKey"]
    ),
    Region = Amazon.RegionEndpoint.GetBySystemName(builder.Configuration["AWS:Region"])
};

builder.Services.AddDefaultAWSOptions(awsOptions);
builder.Services.AddAWSService<IAmazonDynamoDB>();
builder.Services.AddScoped<IDynamoDBContext, DynamoDBContext>();

builder.Services.AddAWSService<IAmazonCognitoIdentityProvider>();
builder.Services.AddScoped<CognitoAuthService>();

builder.Services.AddHttpClient();

// Controllers e Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("allowMobile", op =>
        op.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// Injeções customizadas do projeto
builder.Services.AddDependencyInjectionConfiguration();

// Configuração Cognito
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var region = builder.Configuration["AWS:Region"];
        var userPoolId = builder.Configuration["AWS:UserPoolId"];
        options.Authority = $"https://cognito-idp.{region}.amazonaws.com/{userPoolId}";
        options.TokenValidationParameters.ValidateAudience = false;
    });



var app = builder.Build();

// Swagger e OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Exception Handler global
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.ContentType = "application/json";

        var error = context.Features.Get<IExceptionHandlerFeature>();
        if (error != null)
        {
            var errorModel = new ResultData
            {
                StatusCode = context.Response.StatusCode,
                Message = error.Error.Message,
                Errors = [error.Error.Message]
            };

            var json = JsonConvert.SerializeObject(errorModel);
            await context.Response.WriteAsync(json, Encoding.UTF8);
        }
    });
});

app.UseHsts();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("allowMobile");
app.UseAuthentication();
app.UseAuthorization();

app.UseEndpoints(endpoints => endpoints.MapControllers());

app.MapAuthEndpoints();
app.MapClimasEndpoints();
app.MapPaisesEndpoints();
app.MapFavoritosEndpoints();

app.Run();
