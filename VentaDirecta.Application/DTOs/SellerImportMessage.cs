namespace VentaDirecta.Application.DTOs;

public class SellerImportMessage
{
    public Guid MessageId { get; set; } = Guid.NewGuid();

    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
}
