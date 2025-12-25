using System;

namespace Orders.Data;

public class CustomerView
{
    public int CustomerId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public string? City { get; set; }
    public DateOnly? RegistrationDate { get; set; }
}


