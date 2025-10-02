// EBook.cs
using System;
using System.Collections.Generic;  // for List<>

// EBook class inherits from BookProduct class
class EBook : BookProduct            
{
    public EBook() : base() { }

    public EBook(string name, double price, NameType author, int pages)        
        : base(name, price, author, pages) { }
    
    public override string GetProdTypeStr() => "E book";            // Override method to return "E book"
}