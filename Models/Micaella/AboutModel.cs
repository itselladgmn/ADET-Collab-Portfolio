namespace ADETPairPortfolio.Models.Micaella;

public class AboutModel
{
    public string PhotoPath { get; set; } = "";
    public string PhotoAlt { get; set; } = "";
    public string Heading { get; set; } = "";
    public List<TextPart> Intro { get; set; } = new();
    public List<InterestItem> Interests { get; set; } = new();
    public List<string> Skills { get; set; } = new();
    public List<string> Languages { get; set; } = new();
}

/// <summary>A piece of the intro paragraph; Bold = true renders as &lt;strong&gt;.</summary>
public class TextPart
{
    public string Text { get; set; } = "";
    public bool Bold { get; set; }
}

public class InterestItem
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
}
