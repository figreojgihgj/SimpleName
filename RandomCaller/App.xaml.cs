using Microsoft.UI.Xaml;
using RandomCaller.Views;

namespace RandomCaller;

public partial class App : Application  // 必须继承 Application
{
    public static Window MainWindow { get; private set; } = null!;

    public App()
    {
        InitializeComponent();  // 现在应能识别
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = new MainWindow();
        MainWindow.Content = new MainPage();
        MainWindow.Activate();
    }
}