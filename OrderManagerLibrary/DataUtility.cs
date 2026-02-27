using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderManagerLibrary.Models; //Uses model classes
using Microsoft.EntityFrameworkCore; //Needed for EF Core methods like .ToListAsync()

namespace OrderManagerLibrary
{
    //Provides methods to access the database
    public class DataUtility
    {
        //Gets a list of all baskets (with shopper info)
        //Marked async so it can load data while the rest of the app keeps working
        public static async Task<List<Basket>> GetAllBasketsAsync()
        {
            OMSContext context = new OMSContext(); //Create a new database context

            try
            {
                List<Basket> baskets = await context.Basket.ToListAsync(); //Get all baskets from database
                List<Shopper> shoppers = await context.Shopper.ToListAsync(); //Get all shoppers from database

                //Loop through each basket to assign its matching shopper
                foreach (Basket basket in baskets)
                {
                    //Loop through list of shoppers from database to find the matching shopper
                    foreach (Shopper shopper in shoppers)
                    {
                        if (shopper.IdShopper == basket.IdShopper) //If the shopper's shopper ID matches with basket's shopper ID
                        {
                            basket.Shopper = shopper; //Link this shopper to the basket
                            break; //Stop searching once correct shopper found
                        }
                    }
                }

                return baskets; //Return list of baskets with correct shopper assigned per basket
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetAllBasketsAsync: " + ex.Message); //Display error message
                return new List<Basket>(); //Return an empty list
            }
            finally
            {
                context.Dispose(); //Close the database connection
            }
        }

        //Gets a list of all products from the database
        //Marked async so it can load data while the rest of the app keeps working
        public static async Task<List<Product>> GetAllProductsAsync()
        {
            OMSContext context = new OMSContext(); //Create a new database context

            try
            {
                return await context.Product.ToListAsync(); //Return product list
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetAllProductsAsync: " + ex.Message); //Display error message
                return new List<Product>(); //Return empty list
            }
            finally
            {
                context.Dispose(); //Close the database connection
            }
        }

        //Gets all basket items for specific basket
        //Marked async so it can load data while the rest of the app keeps working
        public static async Task<List<BasketItem>> GetBasketItemsAsync(int basketId)
        {
            OMSContext context = new OMSContext(); //Create a new database context

            try
            {
                //Load items that belong to the selected basket
                List<BasketItem> basketItems = await context.BasketItem
                    .Where(bi => bi.IdBasket == basketId) //Only where given basket matches basketItem's Basket ID
                    .ToListAsync(); //Convert result to list

                List<Product> products = await context.Product.ToListAsync(); //Get all products from database
                List<Basket> baskets = await context.Basket.ToListAsync(); //Get all baskets from database

                //Loop through each basket item from baskets list, and assign Product and Basket to each basket item
                foreach (BasketItem basketItem in basketItems)
                {
                    //Loop through each product in products list, find and attach the matching product
                    foreach (Product product in products)
                    {
                        if (product.IdProduct == basketItem.IdProduct) //If the product's product ID matches with basketItem's product ID
                        {
                            basketItem.Product = product; //Link this product to basket item
                            break; //Stop searching once correct product found
                        }
                    }

                    //Loop through each basket in baskets list, find and attach the matching basket
                    foreach (Basket basket in baskets)
                    {
                        if (basket.IdBasket == basketItem.IdBasket) //If the basket's basket ID matches with basketItem's basket ID
                        {
                            basketItem.Basket = basket; //Link this basket to basket item
                            break; //Stop searching once correct basket found
                        }
                    }
                }

                return basketItems; //Return the basket items list with the correct basket and product assigned to the correct basket item      
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetBasketItemsAsync: " + ex.Message); //Print error message
                return new List<BasketItem>(); //Return empty list
            }
            finally
            {
                context.Dispose(); //Close the database connection
            }
        }

        //Adds a new basket item to the database (new basketItem ID is the maximum plus 1)
        //Marked async so it can load data while the rest of the app keeps working
        public static async Task AddBasketItemAsync(BasketItem newItem)
        {
            OMSContext context = new OMSContext(); //Create a new database context

            try
            {
                int maxId = 0; //Stores the highest item ID

                //Get all basket items from the database
                List<BasketItem> allBasketItems = await context.BasketItem.ToListAsync(); //Load all rows into a list

                //If the basket items list is not empty
                if (allBasketItems.Count > 0)
                {
                    //Loop through each basket item to find the highest ID
                    foreach (BasketItem basketItem in allBasketItems)
                    {
                        if (basketItem.IdBasketItem > maxId) //If this basket item's ID is bigger than the current max
                        {
                            maxId = basketItem.IdBasketItem; //Update the maxId
                        }
                    }
                }

                newItem.IdBasketItem = maxId + 1; //Set new item's ID to the next number

                context.BasketItem.Add(newItem); //Add new item to the context
                await context.SaveChangesAsync(); //Save changes to database
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in AddBasketItemAsync: " + ex.Message); //Print error message
            }
            finally
            {
                context.Dispose(); //Close the database connection
            }
        }
    }
}
