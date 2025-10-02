// NameType.cs
using System;
using System.Collections.Generic;  // for List<>

// NameType struct
public struct NameType
{
    public string FirstName;            // first name
    public string LastName;            // last name

    public NameType(string first, string last)
    {
        FirstName = first;
        LastName = last;
    }

    public override string ToString() => $"{FirstName} {LastName}".Trim();           // override ToString() method to return full name 
    
}
