using System;

namespace TASK3;

public class Library : Book
{

List<Book> books = new List<Book>();

public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void RemoveBook(Book book)
    {
        books.Remove(book);
    }
        public void Everything()
    {
        foreach (var book in books)
        {
                    System.Console.WriteLine($"{book.Title}".PadRight(25)+$"{book.Author}".PadRight(18)+$"{book.PagesCount}".PadRight(8)+$"{book.Year}".PadRight(8));
        }
    }
    public void TitleBook(string title)
    {
       List<Book> Tbooks=books.Where(item=>item.Title.ToLower().Contains(title.ToLower())).ToList();
       foreach (var book in Tbooks)
       {
          System.Console.WriteLine($"{book.Title}".PadRight(15));
       }
    }
    public void AuthorName(string author)
    {
List<Book> Abooks=books.Where(item=>item.Author.ToLower().Contains(author.ToLower())).ToList();
       foreach (var book in Abooks)
       {
          System.Console.WriteLine($"{book.Title}".PadRight(15));
       }    }

}
