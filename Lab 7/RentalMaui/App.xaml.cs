using RentalMaui.Services;

namespace RentalMaui;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell()) { Title = "Прокат товарів", Width = 1100, Height = 780 };

        // Життєвий цикл: після повернення до застосунку списки перечитують дані з бази
        window.Resumed += (_, _) => DataChangedMessage.Send();

        return window;
    }
}
