using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
//#nullable disable turns off C#’s null-checking rules so the compiler stops warning you about null values.
//#nullable disable
namespace MyFirstAspNetCoreWebApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Sku { get; set; } = string.Empty;
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }


        [Required]
        public int CategoryId { get; set; }
        //[JsonIgnore] tells the program not to show that property in the JSON output.
        [JsonIgnore]
        public virtual Category? Category { get; set; }
    }
}
