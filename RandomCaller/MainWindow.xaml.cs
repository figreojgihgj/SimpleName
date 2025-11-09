using Microsoft.UI.Xaml;

namespace RandomCaller  // 与 x:Class 中的命名空间一致
{
    public sealed partial class MainWindow : Window  // 类名与 x:Class 中的类名一致
    {
        public MainWindow()
        {
            InitializeComponent();  // 现在应该能识别
        }
    }
}