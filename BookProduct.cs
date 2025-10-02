// BookProduct.cs
using System;
using System.Collections.Generic;  // for List<>


abstract class BookProduct : Product
{
    public NameType Author { get; set; }
    public int Pages { get; set; }

    public BookProduct() : base() { }

    public BookProduct(string name, double price, NameType author, int pages)
        : base(name, price)
    {
        Author = author;
        Pages = pages;
    }

    public override void DisplayContentsInfo()
    {
        Console.WriteLine($"Author: {Author}\nPages: {Pages}");
    }
    public override string GetProdTypeStr() => "Book";
    public override void DisplayProdInfo()
    {
        base.DisplayProdInfo(); // inherited product info
        
    }
}
