using Microsoft.VisualBasic;
using System;
using System.Net.NetworkInformation;

enum Genre
{
    Fiction,
    NonFiction,
    Science
}
class Program
{
    static void Main(string[] args)
    {
        Book b1 = new Book();


        #region Q1
        // Q-1: Add a private string password = "secret"; field to a Book class. Try to print it from Main
        //(outside the class). What happens, and why?
        //Console.WriteLine( b1.password = "secret"); // This line will cause a compilation error because 'password' is private
        #endregion

        #region Q2
        //Q-2: Add an internal int copiesInStock = 5; field to Book.Print it from Main.Does it compile? 
        //Why?
        //Console.WriteLine(b1.copiesInStock = 10); // This line is valid because 'copiesInStock' is internal and accessible within the same assembly
        #endregion


        #region Q3
        //Q-3: Add a public string Title; field to Book. Print it from Main. Does it compile? Why?
        //Console.WriteLine(b1.Title);
        #endregion

        #region Q4
        //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
        //it Genre.Science, and print it.
        //b1.Genre = Genre.Science;
        //Console.WriteLine(b1.Genre);
        #endregion

        #region Q5
        //Q5 :Using the Genre enum above, print the underlying int value of
        //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int

        //Console.WriteLine((int)Genre.Fiction);
        //Console.WriteLine((int)Genre.NonFiction);
        //Console.WriteLine((int)Genre.Science);
        #endregion

        #region Q6
        //Given int genreNumber = 1;, cast it into a Genre value and print the result. 

        //int genreNumber = 1;
        //Genre genre = (Genre)genreNumber;
        //Console.WriteLine(genre); 
        #endregion

        #region Q7
        //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.


        //Genre genre = Genre.Fiction;
        //string genreText = genre.ToString();
        //Console.WriteLine(genreText);
        #endregion

        #region Q8
        //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and 
        //print the result.
        //string genreText = "Science";

        //Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);

        //Console.WriteLine(genre);
        #endregion

        #region Q9
        //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to 
        //attempt the conversion.Print "Unknown genre" if it fails.
        
        
        string genreText = "Mystery";
        bool isValid = Enum.TryParse<Genre>(genreText, out Genre genre);
        if (isValid)
        {
            Console.WriteLine(genre);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
        #endregion
    }
}
class Book
{
    private string password = "secret";
    internal int copiesInStock = 5;
    public string Title;
    public Genre Genre ;
}