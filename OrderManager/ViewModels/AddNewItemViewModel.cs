using OrderManagerLibrary;
using OrderManagerLibrary.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel; //Needed for INotifyPropertyChanged
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace OrderManager.ViewModels
{
    //ViewModel - provides data to AddNewItemView and stores selected values
    //Implements INotifyPropertyChanged so the UI updates when values change
    public class AddNewItemViewModel : INotifyPropertyChanged
    {
        //Fields
        private Basket selectedBasket; //Stores which basket user selected
        private Product selectedProduct; //The product selected by the user
        private byte quantity; //Quantity entered by the user


        //Properties
        public ObservableCollection<Basket> Baskets { get; set; } //List of all baskets loaded from database, to show in the ComboBox
        public ObservableCollection<Product> Products { get; set; } //List of all products loaded from database, to show in the ComboBox

        public Basket SelectedBasket
        {
            get { return selectedBasket; } //Gets selected basket
            set
            {
                selectedBasket = value; //Sets the selected basket
                OnPropertyChanged("SelectedBasket"); //Call the event to update the UI
            }
        }

        public Product SelectedProduct
        {
            get { return selectedProduct; }
            set
            {
                selectedProduct = value; //Sets the selected product
                OnPropertyChanged("SelectedProduct"); //Call the event to update the UI
            }
        }

        public byte Quantity
        {
            get { return quantity; } //Gets the quantity value
            set
            {
                quantity = value; //Sets the quantity value
                OnPropertyChanged("Quantity"); //Call the event to update the UI
            }
        }

        //Constructor
        public AddNewItemViewModel()
        {
            Baskets = new ObservableCollection<Basket>(); //Initialize empty basket list
            Products = new ObservableCollection<Product>(); //Initialize empty product list
            LoadData(); //Load data from the database
        }

        //Loads the list of baskets and products from database
        //Marked async so the program can continue running while waiting for the data
        private async void LoadData()
        {
            var baskets = await DataUtility.GetAllBasketsAsync(); //load all baskets from database
            var products = await DataUtility.GetAllProductsAsync(); //load all products from database

            Baskets.Clear(); //Clear existing list

            //for each basket add each to Baskets ObservableCollection
            foreach (var b in baskets)
            {
                Baskets.Add(b); 
            }

            Products.Clear(); //Clear existing list

            //for each product add each to Products ObservableCollection
            foreach (var p in products)
            {
                Products.Add(p);
            }

            OnPropertyChanged("Baskets"); //Tell UI that basket list is ready
            OnPropertyChanged("Products"); //Tell UI that product list is ready
        }

        //Event is required to implement interface INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged; //UI listens to this event

        //Calls the PropertyChanged event to tell the UI to refresh the value shown on screen
        private void OnPropertyChanged(string property)
        {
            if (PropertyChanged != null) //Check if anything is listening (UI)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(property)); //Raise event with the property name
            }
        }
    }
}
