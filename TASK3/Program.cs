
using TASK3;

Book book1=new Book()
{
    Title="Math",
    Author="Pifogor",
    PagesCount=575,
    Year=2012
};

Book book2=new Book()
{
    Title="1001Night",
    Author="Shakespire",
    PagesCount=375,
    Year=1900
};

Book book3=new Book()
{
    Title="Romeo&Julietta",
    Author="Shakespire",
    PagesCount=475,
    Year=1800
};

Library library=new Library();
library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);

library.Everything();
System.Console.WriteLine();
System.Console.WriteLine();

library.AuthorName("shakes");