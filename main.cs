// Program.cs
using System;
using System.Collections.Generic;  // for List<>

class Program
{
    static void Main()
    {
        NameType singer1 = new NameType("Taylor", "Swift");
        NameType singer2 = new NameType("Sabrina", "Carpenter");
        NameType director1 = new NameType("Christopher", "Nolan");
        NameType director2 = new NameType("George", "Lucas");
        NameType author1 = new NameType("Ernest", "Hemmingway");
        NameType author2 = new NameType("Rick", "Riordan");
        NameType owner = new NameType("Khadija", "Warraich");

        var music1 = new AudioProduct("The Tortured Poets Department", 12.99, singer1) { Genre = GenreType.Pop, ReviewRate = 9.8f };           // ID = 1
        
        var movie1 = new VideoProduct("Interstellar", 24.99, director1, 2014, 169) { FilmRate = FilmRateType.PG, ReviewRate = 9.7f}; // ID = 2
        
        var music2 = new AudioProduct("Short n’ Sweet", 13.75, singer2) { Genre = GenreType.Pop, ReviewRate = 9.6f };  // ID = 3
        
        var music3 = new AudioProduct("The Secret of Us", 13.99, new NameType("Gracie", "Abrams")) { Genre = GenreType.Pop, ReviewRate = 9.2f }; // ID = 4 (gonna get removed)

        
        var book1 = new EBook("The Old Man and the Sea", 8.3, author1, 127) { ReviewRate = 9.5f };                         // ID = 5
        
        var movie2 = new VideoProduct("Star Wars", 22.0, director2, 1977, 120) { FilmRate = FilmRateType.PG, ReviewRate = 8.5f }; // ID = 6
        
        var book2 = new PaperBook("Percy Jackson", 15.99, author2, 370) { ReviewRate = 8.8f }; 
        
        var music8 = new AudioProduct("Bohemian Rhapsody", 14.5, new NameType("Queen", "")) { Genre = GenreType.Rock,  ReviewRate = 9.9f  };
        
        var book3 = new PaperBook("Pride and Prejudice", 11.25, new NameType("Jane", "Austen"), 279){ReviewRate = 9.3f};


        var cart = new Cart(owner);
        
        cart.AddItem(music1);
        cart.AddItem(music2);
        cart.AddItem(music3);
        cart.AddItem(movie1);
        
        cart.AddItem(book1);
        cart.AddItem(book2);
        cart.AddItem(movie2);
        cart.AddItem(music8); // does not add because cart is full here
        
        cart.RemoveItem(book2.ProductID); //removing these products
        cart.RemoveItem(music3.ProductID);
        
        cart.AddItem(book3); // this adds because our cart only has 5 items!
        cart.DisplayCart();
    }
}