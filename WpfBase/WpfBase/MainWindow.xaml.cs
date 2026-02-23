using System.Windows;

namespace WpfBase
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainWindowContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = (MainWindowContext)DataContext;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _context.Val += 1;
        }
    }
}
