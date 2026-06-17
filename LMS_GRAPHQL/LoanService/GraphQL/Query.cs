namespace LoanService.GraphQL;

public class Query
{
    public string Hello(string? name = null) => $"Hello {name ?? "LoanService"}";
}