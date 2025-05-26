using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Models
{
    public class WhitelabelSettings
    {
        [Required]
        public string PrimaryColor { get; set; }

        [Required]
        public string SecondaryColor { get; set; }

        
        //public string CompanyName { get; set; }
        //public string PrimaryHover { get; set; }
        //public string SecondaryHover { get; set; }
        //public string LogoUrl { get; set; }
        //public string FaviconUrl { get; set; }
        //public string Theme { get; set; }
        //public string FontFamily { get; set; }
        //public string CustomCss { get; set; }
        //public string CustomJs { get; set; }
        //public string HeaderHtml { get; set; }
        //public string FooterHtml { get; set; }
        //public string CustomMetaTags { get; set; }
    }

}
