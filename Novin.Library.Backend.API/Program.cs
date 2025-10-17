using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Novin.Library.Backend.API.Data;
using Novin.Library.Backend.API.Entities;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<LibraryDatabase>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("LibDB"));
});
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "ToDo API",
        Description = "An ASP.NET Core Web API for managing ToDo items",
        TermsOfService = new Uri("https://example.com/terms"),
        Contact = new OpenApiContact
        {
            Name = "Example Contact",
            Url = new Uri("https://example.com/contact")
        },
        License = new OpenApiLicense
        {
            Name = "Example License",
            Url = new Uri("https://example.com/license")
        }
    });
});
var app = builder.Build();
if (builder.Environment.IsDevelopment())
{
    app.UseSwaggerUI(options => // UseSwaggerUI is called only in Development.
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        options.RoutePrefix = string.Empty;
    });
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapGet("/books/list", (LibraryDatabase db) =>
{
    return db.Books.ToList();
});
app.MapPost("/add/books", (LibraryDatabase db, Book book) =>
{
    db.Books.Add(book);
    db.SaveChanges();
});
app.MapPost("/update/books", (LibraryDatabase db, Book book) =>
{
    db.Books.Update(book);
    db.SaveChanges();
});
app.MapPost("/remove/books{id}", (LibraryDatabase db, int id) =>
{
    var book = db.Books.Find(id);
    if (book != null)
    {
        db.Books.Remove(book);
        db.SaveChanges();
    }
});

app.MapGet("/members/list", (LibraryDatabase db) =>
{
    return db.Members.ToList();
});
app.MapPost("/add/member", (LibraryDatabase db, Member member) =>
{
    db.Members.Add(member);
    db.SaveChanges();
});
app.MapPost("/update/member", (LibraryDatabase db, Member membe) =>
{
    db.Members.Update(membe);
    db.SaveChanges();
});
app.MapPost("/remove/member{id}", (LibraryDatabase db, int id) =>
{
    var member = db.Members.Find(id);
    if (member!=null)
    {
        db.Members.Remove(member);
        db.SaveChanges();
    }
});
app.MapGet("/borrows/list", (LibraryDatabase db) =>
{
    return db.Borrows.Include(m => m.Book).Include(m => m.Member).ToList();
});
app.MapPost("/add/borrow", (LibraryDatabase db, Borrow borrow) =>
{
    db.Borrows.Add(borrow);
    db.SaveChanges();
});
app.MapPost("/update/borrow", (LibraryDatabase db, Borrow borrow) =>
{
    db.Borrows.Update(borrow);
    db.SaveChanges();
});
app.MapPost("/remove/borrow", (LibraryDatabase db, int id) =>
{
    var borrow = db.Borrows.Find(id);
    if (borrow!=null)
    {
        db.Borrows.Remove(borrow);
        db.SaveChanges();
    }
});
app.Run();
