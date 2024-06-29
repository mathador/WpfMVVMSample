using WpfMVVMSample.ViewModels;

namespace WpfMVVMSample.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public sealed partial class MainWindow : Window
{
    private readonly ILogger<MainWindow> _logger;

    public MainWindow(ILogger<MainWindow> logger, UserViewModel userViewModel)
    {
        _logger = logger;

        _logger.LogDebug("Before InitializeComponent");
        InitializeComponent();
        _logger.LogDebug("After InitializeComponent");

        DataContext = userViewModel;
    }
}
