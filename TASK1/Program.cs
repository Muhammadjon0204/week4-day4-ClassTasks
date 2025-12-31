
using TASK1;

Library library=new Library();

Book book1=new Book()
{
  Title="1001Night",
  Author="Shakespiere",
  Year=1900,
  Genre="Romantic"  
};
Book book2=new Book()
{
  Title="Dead Walker",
  Author="Klark Marcus",
  Year=2022,
  Genre="Scary"  
};
Book book3=new Book()
{
  Title="Formula1",
  Author="David",
  Year=2025,
  Genre="Science"  
};

library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);

System.Console.WriteLine("================== By Author ==================");
var byAuthor=library.SearchBookByAuthor("s");
foreach (var item in byAuthor)
{
    System.Console.WriteLine($"{item.Author}".PadRight(20)+$"{item.Title}".PadRight(15)+$"{item.Year}".PadRight(9)+$"{item.Genre}".PadRight(15));
}
System.Console.WriteLine();

System.Console.WriteLine("================== By Year ==================");
var byYear=library.SearchBookByYear(1900);
foreach (var item in byYear)
{
    System.Console.WriteLine($"{item.Author}".PadRight(20)+$"{item.Title}".PadRight(15)+$"{item.Year}".PadRight(9)+$"{item.Genre}".PadRight(15));
}

System.Console.WriteLine();
System.Console.WriteLine("================== By Genre ==================");
var byGenre=library.SearchBookByGenre("sc");
foreach (var item in byGenre)
{
    System.Console.WriteLine($"{item.Author}".PadRight(20)+$"{item.Title}".PadRight(15)+$"{item.Year}".PadRight(9)+$"{item.Genre}".PadRight(15));
}

System.Console.WriteLine();
System.Console.WriteLine($"All book count in library : {library.BoolCount()}");
library.RemoveBook(book2);
System.Console.WriteLine($"All book count in library : {library.BoolCount()}");
