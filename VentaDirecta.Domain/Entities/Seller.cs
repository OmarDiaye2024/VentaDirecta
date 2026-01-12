namespace VentaDirecta.Domain.Entities;

public class Seller
{
    public Guid Id { get; private set; }

    public string FullName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string Phone { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public string? CreatedBy { get; private set; } = null!;
    public DateTime? UpdatedAt { get; private set; }
    public string? UpdatedBy { get; private set; } = null!;

    private Seller() { } // EF Core

    public Seller(string fullName, string email, string phone, string? createdBy = null)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        Email = email;
        Phone = phone;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    public void Update(string fullName, string email, string phone, string? updatedBy = null)
    {
        FullName = fullName;
        Email = email;
        Phone = phone;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }

    public void Deactivate(string? updatedBy = null)
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }


    public void Reactivate(string fullName, string phone, string? updatedBy = null)
    {
        FullName = fullName;
        Phone = phone;
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }
}
