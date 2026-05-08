public class Country
{
    public int Id { get; set; } // ISO 3166-1 alpha-2 country code, e.g. "US", "TW"
    public string Name { get; set; } // Country name, e.g. "United States", "Taiwan"

    public ICollection<Account> Accounts { get; set; }
}