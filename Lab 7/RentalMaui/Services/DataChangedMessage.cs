using CommunityToolkit.Mvvm.Messaging;

namespace RentalMaui.Services;

// Повідомлення «дані змінилися»: форми його надсилають, сторінки-списки отримують і оновлюються
public sealed class DataChangedMessage
{
    public static void Send() => WeakReferenceMessenger.Default.Send(new DataChangedMessage());
}
