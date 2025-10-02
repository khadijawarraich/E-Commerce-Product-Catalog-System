// Cart.cs
using System;

using System.Collections.Generic;

// Cart class
class Cart
{
    private int itemNum = 0;         // number of items in the cart
    private const int MAX_ITEMS = 7;        // maximum number of items allowed in the cart
    private List<Product> items = new List<Product>();  // list to store items in the cart
    public NameType Owner { get; set; }                 // owner of the cart
    public Cart(NameType owner)                        
    {
        Owner = owner;                
    }

    private bool IsCartFull() => items.Count >= MAX_ITEMS;        // method to check if the cart is full

    public bool AddItem(Product product)                           // method to add an item to the cart
    {
        if (IsCartFull()) return false;                            // if the cart is full, return false
        items.Add(product);                                       // add the item to the list
        itemNum++;                                                 // increment the item count                        
        return true;

    }

    public bool RemoveItem(int productID)                          // method to remove an item from the cart
    {
        var item = items.Find(p => p.ProductID == productID);      // find the item with the given ID
        if (item != null)                                         // if the item is found
        {
            items.Remove(item);                                   // remove the item from the list    
            itemNum--;                                             // decrement the item count
            return true;                                           // return true
        }
        return false;                                              // if the item is not found, return false

    }
    public int GetItemNum() => itemNum;                           // method to get the number of items in the cart
    
    public void DisplayCart()                                     // method to display the cart
    {
        Console.WriteLine("\nMy Cart\n======\n");
        Console.WriteLine($"Cart Owner: {Owner}\n");
        double total = 0;
        foreach (var item in items)
        {
            item.DisplayProdInfo();                                // display the product info
            Console.WriteLine();                                  
            total += item.Price;                                   // calculate the total price
        }
        Console.WriteLine("===== Summary of Purchase ======");
        Console.WriteLine($"Total number of purchases: {items.Count}");
        Console.WriteLine($"Total purchasing amount: ${total:F2}");
        Console.WriteLine($"Average cost: ${(items.Count > 0 ? total / items.Count : 0):F2}\n");
    }
}