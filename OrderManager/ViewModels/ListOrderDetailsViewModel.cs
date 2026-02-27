using OrderManagerLibrary;
using OrderManagerLibrary.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManager.ViewModels
{
    //ViewModel – provides data for ListOrderDetailsView
    //Implements INotifyPropertyChanged so the UI updates when values change
    public class ListOrderDetailsViewModel : INotifyPropertyChanged
    {
        //Fields
        private Basket selectedBasket; //Stores selected basket

        //Properties
        public ObservableCollection<Basket> Baskets { get; set; } //List of baskets for ComboBox
        public ObservableCollection<BasketItem> BasketItems { get; set; } //Items shown in DataGrid

        public Basket SelectedBasket
        {
            get { return selectedBasket; } //gets selected basket
            set
            {
                selectedBasket = value; //Sets the selected basket
                OnPropertyChanged("SelectedBasket"); //Notify UI of basket change
                LoadBasketItems(); //load items for this basket
            }
        }

        //Constructor
        public ListOrderDetailsViewModel()
        {
            Baskets = new ObservableCollection<Basket>(); //Initialize basket list
            BasketItems = new ObservableCollection<BasketItem>(); //Initialize basket item list
            LoadBaskets(); //Load baskets from the database
        }

        //Loads all baskets and their linked shoppers
        //Marked async so the program can continue running while waiting for the data
        private async void LoadBaskets()
        {
            var baskets = await DataUtility.GetAllBasketsAsync(); //get list of baskets from database

            Baskets.Clear(); //Clear existing list

            //for each basket add each to Baskets ObservableCollection
            foreach (var b in baskets)
            {
                Baskets.Add(b);
            }
        }

        //Loads the items inside the selected basket
        //Marked async so the program can continue running while waiting for the data
        public async Task LoadBasketItems()
        {
            if (selectedBasket != null) //Only runs if a basket is selected
            {
                var items = await DataUtility.GetBasketItemsAsync(selectedBasket.IdBasket);  //Load basket items

                BasketItems.Clear(); //Clear existing list

                //for each basket add each to Baskets ObservableCollection
                foreach (var item in items)
                {
                    BasketItems.Add(item);
                }
            }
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
