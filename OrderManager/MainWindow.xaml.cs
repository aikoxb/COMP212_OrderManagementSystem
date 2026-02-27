using OrderManager.ViewModels;
using OrderManager.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OrderManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ListOrderDetailsViewModel listOrderDetailsViewModel; //Store reference to the ViewModel used in ListOrderDetailsView

        public MainWindow()
        {
            InitializeComponent();
            listOrderDetailsViewModel = (ListOrderDetailsViewModel)ctrlListOrderDetailsView.DataContext; //Get the ViewModel used in ListOrderDetailsView
            btnListOrderDetails_Click(null, null); //Show List view by default
        }

        //Show async List Order View when "List Order Details" button is clicked
        private async void btnListOrderDetails_Click(object sender, RoutedEventArgs e)
        {
            ctrlListOrderDetailsView.Visibility = Visibility.Visible; //Show List Order Details View
            ctrlAddNewItemView.Visibility = Visibility.Collapsed; //Hide Add New Item View
            await listOrderDetailsViewModel.LoadBasketItems(); //Refresh basket items
        }

        //Show Add New Item View when "Add Item to Order" button is clicked
        private void btnAddItemToOrder_Click(object sender, RoutedEventArgs e)
        {
            ctrlListOrderDetailsView.Visibility = Visibility.Collapsed; // Hide List Order Details View
            ctrlAddNewItemView.Visibility = Visibility.Visible; // Show Add New Item View
        }

        //Exit the application when "Exit" button is clicked
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}