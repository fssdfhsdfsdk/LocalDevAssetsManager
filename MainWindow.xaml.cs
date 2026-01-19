using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using LocalDevAssetsManager.ViewModels;

namespace LocalDevAssetsManager
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is System.Windows.Controls.TextBox textBox)
            {
                textBox.ScrollToEnd();
            }
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGridRow row && DataContext is MainViewModel vm)
            {
                vm.OpenFolderCommand.Execute(row.Item);
            }
        }
    }
}
