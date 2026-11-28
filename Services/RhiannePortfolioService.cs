using ADETPairPortfolio.Models.Rhianne;

namespace ADETPairPortfolio.Services;

/// <summary>Supplies Rhianne's portfolio data. Edit this file to change her content.</summary>
public class RhiannePortfolioService : IRhiannePortfolioService
{
    public ProfileModel GetProfile()
    {
        return new ProfileModel
        {
            FullName = "Rhianne Joy A. Largo",
            FirstName = "Rhianne",
            Description = "I’m a student who enjoys turning ideas into things people can see and use. I like learning new skills and building projects that are simple, clear, and useful.",
            Program = "Bachelor of Science in Computer Science, Sophomore",
            School = "Polytechnic University of the Philippines",
            About = "I am a creative and passionate person who loves baking, exploring new ideas, and learning new things. I enjoy making things that bring joy to others and expressing myself through my creativity.",
            Email = "rhiannelargo2206@gmail.com"
        };
    }
}
