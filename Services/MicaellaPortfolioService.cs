using ADETPairPortfolio.Models.Micaella;

namespace ADETPairPortfolio.Services;

/// <summary>Supplies Micaella's portfolio data. Edit this file to change her content.</summary>
public class MicaellaPortfolioService : IMicaellaPortfolioService
{
    public PortfolioViewModel GetPortfolio()
    {
        return new PortfolioViewModel
        {
            PageTitle = "Micaella Daguman — About",
            Owner = "Micaella Daguman",
            Year = 2026,

            Navigation = new List<NavItem>
            {
                new() { Id = "about",   Label = "about" },
                new() { Id = "contact", Label = "contact" }
            },

            About = new AboutModel
            {
                PhotoPath = "~/images/micaella/Daguman_Profile.jpg",
                PhotoAlt = "Micaella Daguman",
                Heading = "hello, world.",
                Intro = new List<TextPart>
                {
                    new() { Text = "I'm " },
                    new() { Text = "Micaella Daguman", Bold = true },
                    new() { Text = ", a sophomore student taking up " },
                    new() { Text = "Bachelor of Science in Computer Science", Bold = true },
                    new() { Text = " at " },
                    new() { Text = "Polytechnic University of the Philippines – Manila", Bold = true },
                    new() { Text = ". I enjoy designing, exploring creative ideas, and developing new skills. I'm especially interested in digital art, graphic design, visual storytelling, typography, and creative direction." }
                },
                Interests = new List<InterestItem>
                {
                    new()
                    {
                        Title = "Visual arts & digital illustration",
                        Description = "Exploring ideas through color, composition, and visual expression"
                    },
                    new()
                    {
                        Title = "Graphic design & visual storytelling",
                        Description = "Creating thoughtful and engaging visual experiences"
                    }
                },
                Skills = new List<string>
                {
                    "Communication", "Collaboration", "Creative thinking",
                    "Visual storytelling", "Typography", "Layout & composition",
                    "Color theory", "Digital illustration"
                },
                Languages = new List<string> { "English", "Filipino" }
            },

            Contact = new ContactModel
            {
                Eyebrow = "HAVE AN IDEA? LET'S TALK.",
                HeadingLight = "let's create",
                HeadingBold = "something meaningful",
                Note = "I'd love to hear from you! Whether it's a creative idea, a collaboration, or simply a hello, feel free to reach out.",
                Email = "designwella.ph@gmail.com"
            }
        };
    }
}
