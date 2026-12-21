using System.Windows;

namespace GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetWindowSize();
        }

        // Prozor na početku zauzima 3/4 širine i visine ekrana.
        // Referenca: https://learn.microsoft.com/en-us/dotnet/api/system.windows.systemparameters
        private void SetWindowSize()
        {
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;
        }
    }
}
