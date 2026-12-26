using BusinessLogicLayer;
using BusinessLogicLayer.HttpClients;
using BusinessLogicLayer.Polices;
using DataAccessLayer;
using FluentValidation.AspNetCore;
using Polly;
using ProductMicroService.Api.Middlewares;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);


// add services to the container
builder.Services.AddDataAccessLayer(builder.Configuration);
builder.Services.AddBusinessLogicLayer();

builder.Services.AddControllers();

// convert enums to strings in JSON responses
builder.Services.ConfigureHttpJsonOptions(options =>
{
options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


// add fluent validation
builder.Services.AddFluentValidationAutoValidation();


//add swagger for API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// add CORS policy to allow requests from any origin, method, and header
builder.Services.AddCors(builder =>
{
    builder.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


builder.Services.AddHttpClient<UserMicroserviceClient>(client =>
{
    client.BaseAddress = new Uri($"http://{Environment.GetEnvironmentVariable("USER_MICROSERVICE_HOST")}:{Environment.GetEnvironmentVariable("USER_MICROSERVICE_PORT")}");
})
    .AddPolicyHandler(
     builder.Services.BuildServiceProvider().GetRequiredService<IUserMicroservicesPolices>().GetRetryPolicy()
    );


builder.Services.AddHttpClient<ProductHttpClient>(client =>
{
    client.BaseAddress = new Uri($"http://{Environment.GetEnvironmentVariable("PRODUCT_MICROSERVICE_HOST")}:{Environment.GetEnvironmentVariable("PRODUCT_MICROSERVICE_PORT")}");
});

var app = builder.Build();

// swagger middleware to serve API documentation
app.UseSwagger();
app.UseSwaggerUI();



// add custom exception handling middleware to the pipeline
app.UseExceptionHandligMiddleware();


//routing
app.UseRouting();


// enable CORS
app.UseCors();

// enable HTTPS redirection 
app.UseHttpsRedirection();

// enable authentication and authorization
app.UseAuthentication();
app.UseAuthorization();


// map controller endpoints
app.MapControllers();



app.Run();
