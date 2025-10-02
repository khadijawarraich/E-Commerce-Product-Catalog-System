// AudioProduct.cs
using System;
using System.Collections.Generic;  // for List<>

// AudioProduct class inherits from Product class
class AudioProduct : Product
{
    public NameType Singer { get; set; } // Name of the singer
    public GenreType Genre { get; set; }   // Genre of the music

    public AudioProduct() : base() { } // Default constructor
    
    public AudioProduct(string name, double price, NameType singer) :  base(name, price)         
    {
        Singer = singer;
    }

    public override string GetProdTypeStr() => "Music"; // Override method to return "Music"
    public override void DisplayContentsInfo()  // Override method to display AudioProduct-specific details
    {
        Console.WriteLine($"Singer Name: {Singer}\nGenre: {Genre}");
    }
    
    public override void DisplayProdInfo()
    {
        // Call the base class's DisplayProdInfo method to display the base product info
        base.DisplayProdInfo();
    }

}

