using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using TestProjrctBookShop.DataAccess;
using TestProjrctBookShop.EmailServices;
using TestProjrctBookShop.Extenstion;
using TestProjrctBookShop.FeaturesCQRS.Books.Handlers;
using TestProjrctBookShop.FolderMiddleware;
using TestProjrctBookShop.Helpers;
using TestProjrctBookShop.Model;
using TestProjrctBookShop.Services.AuthServices;
using TestProjrctBookShop.Services.BookService;
using TestProjrctBookShop.Validator;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddMediatR(typeof(CreateNewBookHandler).Assembly);
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookDTOValidator>();
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddSingleton<IMemoryCache, MemoryCache>();

builder.Services.AddDbContext<AppDBContext>(options =>
{
    options.UseSqlServer(
    builder.Configuration.GetConnectionString("conText"));
});

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDBContext>()
    .AddDefaultTokenProviders();



builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));
builder.Services.AddOptionsJWT(builder.Configuration);

builder.Services.OptionsSwagger();

var app = builder.Build();




// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
