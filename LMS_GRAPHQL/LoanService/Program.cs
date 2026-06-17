using LoanService.GraphQL;

var builder = WebApplication.CreateBuilder(args);

builder.Services
	.AddGraphQLServer()
	.AddQueryType<Query>();

var app = builder.Build();

app.MapGraphQL("/graphql");
app.MapGet("/", () => "LoanService GraphQL endpoint is available at /graphql");

app.Run();
