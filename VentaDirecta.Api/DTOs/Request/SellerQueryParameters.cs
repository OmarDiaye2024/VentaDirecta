namespace VentaDirecta.Api.DTOs.Request;

public class SellerQueryParameters
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
