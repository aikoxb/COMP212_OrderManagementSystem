using OrderManager.ViewModels;
using OrderManagerLibrary;
using OrderManagerLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace OrderManager.Views
{
    /// <summary>
    /// Interaction logic for AddNewItemView.xaml
    /// </summary>
    public partial class AddNewItemView : UserControl
    {
        public AddNewItemView()
        {
            InitializeComponent();
            DataContext = new AddNewItemViewModel(); //Connects this view to its ViewModel so the UI can load and update data using bindings
        }


        //Occurs when the user clicks the Cancel button
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            //Clear values from ComboBox and Textbox
            cboBasketAddItem.Text = "";
            cboProducts.Text = "";
            txtQuantity.Text = "";

            //Output cancel message
            MessageBox.Show("Cancelled. No data was saved.");
        }

        //Occurs when the user clicks the Save button
        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Get the current ViewModel from DataContext
            AddNewItemViewModel viewModel = (AddNewItemViewModel)DataContext;

            //If button is clicked and basket isn't selected, display error message
            if (viewModel.SelectedBasket == null)
            {
                MessageBox.Show("Please select a basket.");
                return;
            }

            //If button is clicked and product isn't selected, display error message
            if (viewModel.SelectedProduct == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            //If button is clicked and quantity is 0 or less, display error message
            if (viewModel.Quantity < 1)
            {
                MessageBox.Show("Quantity must be at least 1.");
                return;
            }

            //Create a new BasketItem from selected values
            BasketItem newItem = new BasketItem();
            newItem.IdBasket = viewModel.SelectedBasket.IdBasket; //Set Basket ID
            newItem.IdProduct = viewModel.SelectedProduct.IdProduct; //Set Product ID
            newItem.Quantity = Convert.ToByte(viewModel.Quantity); //Set Quantity

            //Save the new item to database
            await DataUtility.AddBasketItemAsync(newItem);

            //Show confirmation
            MessageBox.Show("New item saved successfully!");

            //Clear values from ComboBox  and Textbox
            cboBasketAddItem.Text = "";
            cboProducts.Text = "";
            txtQuantity.Text = "";
        }
    }
}
