namespace ADETPairPortfolio.Models.Micaella;

/// <summary>Everything Micaella's portfolio page needs to display.</summary>
public class PortfolioViewModel
{
    public string PageTitle { get; set; } = "";
    public string Owner { get; set; } = "";
    public int Year { get; set; }
    public List<NavItem> Navigation { get; set; } = new();
    public AboutModel About { get; set; } = new();
    public ContactModel Contact { get; set; } = new();
}
