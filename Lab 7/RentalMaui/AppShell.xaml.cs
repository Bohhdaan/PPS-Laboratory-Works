using RentalMaui.Pages;

namespace RentalMaui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Сторінки створення/редагування відкриваються поверх списків
        Routing.RegisterRoute(nameof(ClientEditPage), typeof(ClientEditPage));
        Routing.RegisterRoute(nameof(ProductEditPage), typeof(ProductEditPage));
        Routing.RegisterRoute(nameof(RentalEditPage), typeof(RentalEditPage));
    }
}
