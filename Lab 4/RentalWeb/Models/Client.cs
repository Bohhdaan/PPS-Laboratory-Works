using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RentalWeb.Models;

public class Client
{
    public int ClientId { get; set; }

    [Display(Name = "Прізвище")]
    [Required(ErrorMessage = "Вкажіть прізвище")]
    [StringLength(50, ErrorMessage = "Не більше 50 символів")]
    public string LastName { get; set; } = "";

    [Display(Name = "Ім'я")]
    [Required(ErrorMessage = "Вкажіть ім'я")]
    [StringLength(50, ErrorMessage = "Не більше 50 символів")]
    public string FirstName { get; set; } = "";

    [Display(Name = "По батькові")]
    [Required(ErrorMessage = "Вкажіть по батькові")]
    [StringLength(50, ErrorMessage = "Не більше 50 символів")]
    public string MiddleName { get; set; } = "";

    [Display(Name = "Серія паспорта")]
    [Required(ErrorMessage = "Вкажіть серію паспорта")]
    [RegularExpression("^[АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ]{2}$", ErrorMessage = "Серія — дві великі українські літери, наприклад КВ")]
    public string PassportSeries { get; set; } = "";

    [Display(Name = "Номер паспорта")]
    [Required(ErrorMessage = "Вкажіть номер паспорта")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Номер — рівно 6 цифр")]
    public string PassportNumber { get; set; } = "";

    [Display(Name = "Місто")]
    [Required(ErrorMessage = "Вкажіть місто")]
    [StringLength(50, ErrorMessage = "Не більше 50 символів")]
    public string City { get; set; } = "";

    [Display(Name = "Вулиця, будинок, квартира")]
    [Required(ErrorMessage = "Вкажіть адресу")]
    [StringLength(100, ErrorMessage = "Не більше 100 символів")]
    public string StreetAddress { get; set; } = "";

    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Вкажіть телефон")]
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Формат телефону: +380XXXXXXXXX")]
    public string Phone { get; set; } = "";

    [JsonIgnore]
    public List<Rental> Rentals { get; set; } = new();

    [JsonIgnore]
    [Display(Name = "ПІБ")]
    public string FullName => $"{LastName} {FirstName} {MiddleName}";

    [JsonIgnore]
    [Display(Name = "Паспорт")]
    public string Passport => $"{PassportSeries} {PassportNumber}";
}
