// Product.cs
using System;
using System.Collections.Generic;  // for List<>

// Abstract class Product
abstract class Product
{
    private static int nextID = 1;                    // auto-incrementing product ID
    
    private static int CreateNewID() => nextID++;     

    public int ProductID { get; private set; }        
    public string ProductName { get; set; }
    public double Price { get; set; }
    public float ReviewRate { get; set; }


    // Default constructor
    public Product()
    {
        ProductID = CreateNewID();
        ProductName = "!No Name Product!";        // default name
        Price = 0.0;
        ReviewRate = 0.0f;
    }

    
    public Product(string prodName, double price)
    {
        ProductID = CreateNewID();                
        ProductName = string.IsNullOrWhiteSpace(prodName) ? "!No Name Product!" : prodName;
        Price = (price > 0.0 && price < 1000.0) ? price : 0.0;     // price must be between 0 and 1000
    }

    // must be implemented by each product classes
    public abstract string GetProdTypeStr();

    // diplay product info
    public virtual void DisplayProdInfo()
    {
        Console.WriteLine($"[{GetProdTypeStr()}]\nProduct ID: {ProductID}   Product Name: {ProductName}\nPrice: ${Price}   Product Review Rate: {ReviewRate}");
        DisplayContentsInfo();   // display subclass-specific info
    }
    public abstract void DisplayContentsInfo();   //subclass override required
}
