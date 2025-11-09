using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using RandomCaller.ViewModels;
using System;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace RandomCaller.Views;

public sealed partial class MainPage : Page
{
    // 直接使用 XAML 中声明的 ViewModel（无需手动 new）
    private MainViewModel? _viewModel;

    public MainPage()
    {
        InitializeComponent();
        // 页面加载完成后，获取 XAML 中的 ViewModel 并设置 DispatcherQueue
        Loaded += MainPage_Loaded;
    }

    private void MainPage_Loaded(object sender, RoutedEventArgs e)
    {
        // 获取 XAML 中声明的 ViewModel 实例
        _viewModel = DataContext as MainViewModel;
        if (_viewModel != null)
        {
            // 设置 DispatcherQueue（关键：确保 UI 线程更新）
            _viewModel.DispatcherQueue = DispatcherQueue;
        }
    }

    /// <summary>
    /// 选择 CSV 文件
    /// </summary>
    private async void SelectCsvFile_Click(object sender, RoutedEventArgs e)
    {
        var filePicker = new FileOpenPicker();
        filePicker.FileTypeFilter.Add(".csv");
        filePicker.SuggestedStartLocation = PickerLocationId.Desktop;

        // 关联窗口句柄（WinUI3 必须）
        var hWnd = WindowNative.GetWindowHandle(App.MainWindow);
        InitializeWithWindow.Initialize(filePicker, hWnd);

        var file = await filePicker.PickSingleFileAsync();
        if (file != null && _viewModel != null)
        {
            _viewModel.LoadCsvFileCommand.Execute(file.Path);
        }
    }
}