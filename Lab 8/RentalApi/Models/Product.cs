using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RentalApi.Models;

public class Product
{
    public int ProductId { get; set; }

    [Display(Name = "Назва")]
    [Required(ErrorMessage = "Вкажіть назву товару")]
    [StringLength(100, ErrorMessage = "Не більше 100 символів")]
    public string Name { get; set; } = "";

    [Display(Name = "Опис")]
    [Required(ErrorMessage = "Вкажіть опис товару")]
    [StringLength(300, ErrorMessage = "Не більше 300 символів")]
    public string Description { get; set; } = "";

    [Display(Name = "Вартість товару, грн")]
    [Range(typeof(decimal), "0.01", "10000000", ParseLimitsInInvariantCulture = true, ErrorMessage = "Вартість має бути більшою за 0")]
    [DisplayFormat(DataFormatString = "{0:0.00}")]
    public decimal Price { get; set; }

    [Display(Name = "Вартість прокату за добу, грн")]
    [Range(typeof(decimal), "0.01", "1000000", ParseLimitsInInvariantCulture = true, ErrorMessage = "Вартість за добу має бути більшою за 0")]
    [DisplayFormat(DataFormatString = "{0:0.00}")]
    public decimal DailyRate { get; set; }

    [JsonIgnore]
    public List<Rental> Rentals { get; set; } = new();
}
