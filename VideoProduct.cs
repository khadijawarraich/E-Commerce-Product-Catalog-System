// VideoProduct.cs
using System;
using System.Collections.Generic;  // for List<>

// VideoProduct class inherits from Product class
class VideoProduct : Product
{
    public NameType Director { get; set; }
    public FilmRateType FilmRate { get; set; }
    public int ReleaseYear { get; set; }
    public int RunTime { get; set; }

    public VideoProduct() : base() { }

    public VideoProduct(string name, double price, NameType director, int year, int runtime)
        : base(name, price)
    {
        Director = director;
        ReleaseYear = year;
        RunTime = runtime;
    }

    public bool IsNewRelease(int year) => ReleaseYear >= year;
    public override string GetProdTypeStr() => "Movie";
    public override void DisplayContentsInfo()
    {
        Console.WriteLine($"Release Year: {ReleaseYear}\nFilm Rating: {FilmRate}\nRuntime: {RunTime}\nDirector Name: {Director}");
    }
    public override void DisplayProdInfo()
    {
        base.DisplayProdInfo(); // show base product info
       
    }
}