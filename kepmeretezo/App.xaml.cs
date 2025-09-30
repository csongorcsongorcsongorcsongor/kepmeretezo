using System.Configuration;
using System.Data;
using System.Windows;
using kepmeretezo.Model;
using kepmeretezo.ViewModel;

namespace kepmeretezo
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private kepmeretezoModel _model;
        private ImageViewModel _viewModel;
        private MainWindow _mainWindow;
        public App()
        {
            Startup += App_Startup;
        }
        private void App_Startup(object sender, StartupEventArgs e)
        {
            _model = new kepmeretezoModel();
            _mainWindow = new MainWindow();
            _viewModel = new ImageViewModel(_model);       
            _mainWindow.DataContext = _viewModel;
            _mainWindow.Show();
        }
    }

}
