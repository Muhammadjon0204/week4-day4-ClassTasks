using System;

namespace TASK1;

public class Library : Book
{

List<Book> books=new List<Book>();

public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void RemoveBook(Book book)
    {
        books.Remove(book);
    }
    public List<Book> SearchBookByAuthor(string author)
    {
        List<Book> a_books=books.Where(book=>book.Author.ToLower().Contains(author.ToLower())).ToList();
         return a_books;
    }
    public List<Book> SearchBookByYear(int year)
    {
       List<Book> y_books=books.Where(book=>book.Year==year).ToList();
         return y_books;   
    }
    public List<Book> SearchBookByGenre(string genre)
    {
      List<Book> g_books=books.Where(book=>book.Genre.ToLower().Contains(genre.ToLower())).ToList();
         return g_books;    
    }
    
    public int BoolCount()
    {
        return books.Count;
    }

}
