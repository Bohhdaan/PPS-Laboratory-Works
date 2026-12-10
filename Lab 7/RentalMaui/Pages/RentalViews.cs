using RentalMaui.Models;
using RentalMaui.Services;

namespace RentalMaui.Pages;

// Короткий список прокатів для карток клієнта і товару
public static class RentalViews
{
    public static void Fill(VerticalStackLayout container, IEnumerable<Rental> rentals, bool showClient)
    {
        container.Children.Clear();

        foreach (var rental in rentals)
        {
            var who = showClient ? rental.Client.FullName : rental.Product.Name;
            var period = $"{Format.Date(rental.IssueDate)} — " +
                         (rental.ReturnDate is null ? "не повернено" : Format.Date(rental.ReturnDate.Value));
            var cost = rental.Cost is null ? "" : $"  ·  {Format.Money(rental.Cost)} грн";

            container.Children.Add(new Border
            {
                Style = (Style)Application.Current!.Resources["ItemCard"],
                Content = new VerticalStackLayout
                {
                    Children =
                    {
                        new Label { Text = $"№{rental.RentalId}  {who}", FontAttributes = FontAttributes.Bold },
                        new Label { Text = period + cost, Style = (Style)Application.Current.Resources["Subtitle"] }
                    }
                }
            });
        }

        if (container.Children.Count == 0)
        {
            container.Children.Add(new Label { Text = "Записів прокату немає.", Style = (Style)Application.Current!.Resources["Subtitle"] });
        }
    }
}
