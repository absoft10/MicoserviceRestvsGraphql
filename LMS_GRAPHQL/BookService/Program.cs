//using BookService.Repos.Implementation;
//using BookService.Repos.Interface;
//using BookService.Services;
//using Microsoft.EntityFrameworkCore;
//using BookService.Data;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddGrpc();
////builder.Services.AddGrpcWeb(); // Enable gRPC-Web if needed

//builder.Services.AddDbContext<BookDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//builder.Services.AddScoped<IBookRepository, BookRepository>();

//builder.Logging.ClearProviders();
//builder.Logging.AddConsole();

//// Configure Kestrel **before building the app**
//builder.WebHost.ConfigureKestrel(options =>
//{
//    options.ListenAnyIP(5001, o => o.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2); // HTTP/2
//});


//var app = builder.Build();

//app.Lifetime.ApplicationStarted.Register(() =>
//{
//    Console.WriteLine("gRPC service running on http://0.0.0.0:5001");
//});

//// Enable gRPC-Web if needed
//app.UseGrpcWeb();
//app.UseRouting();

//// Map gRPC services
//app.MapGrpcService<BookServiceImpl>();

//// HTTP Endpoint (if you want to allow standard web requests)
//app.MapGet("/", () => "gRPC Service is running. Use a gRPC client to communicate.");

//app.Run();


using BookService.Data;
using BookService.GraphQL;
using BookService.Repos.Implementation;
using BookService.Repos.Interface;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BookDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services
    .AddGraphQLServer()
    .AddQueryType<BookQueries>()
    .AddMutationType<BookMutations>();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine("BookService GraphQL service running");
});

app.UseRouting();
app.MapGraphQL("/graphql");
app.MapGet("/", () => "BookService GraphQL endpoint is available at /graphql");
app.Run();
