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

        
       
    }
}

class Book
{
    private string password = "secret";
   
}