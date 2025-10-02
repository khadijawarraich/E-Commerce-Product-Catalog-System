// PaperBook.cs
using System;
using System.Collections.Generic;  // for List<>

// PaperBook class inherits from BookProduct class
class PaperBook : BookProduct
{
    public PaperBook() : base() { }

    public PaperBook(string name, double price, NameType author, int pages)
        : base(name, price, author, pages) { }

    public override string GetProdTypeStr() => "Paper book";            // Override method to return "Paper book"
}
