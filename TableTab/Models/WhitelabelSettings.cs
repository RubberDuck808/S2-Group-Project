using System.ComponentModel.DataAnnotations;

public class WhitelabelSettings
{
    public int Id { get; set; }
    [Required] public string CompanyName { get; set; }
    [Required] public string PrimaryColor { get; set; }
    [Required] public string SecondaryColor { get; set; }

    public string? LogoUrl { get; set; }
    public string? FaviconUrl { get; set; }
    public string? CustomCss { get; set; }
    public string? CustomJs { get; set; }
    public string? HeaderHtml { get; set; }
    public string? FooterHtml { get; set; }
    public string? Theme { get; set; }
    public string? FontFamily { get; set; }
    public string? CustomMetaTags { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; }

    public int RestaurantId { get; set; }

}
