namespace Paczkoranking.Data;

public class Paczkomat
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string City { get; set; } = null!;
    public string PostalCode { get; set; } = null!;

    public static Paczkomat Default => new()
    {
        Address = "ul. Przykładowa 1",
        City = "Wrocław",
        Name = "Paczkomat 1",
        PostalCode = "00-001"
    };
}