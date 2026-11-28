namespace C50_GSatTue_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //(outside the class). What happens, and why?
            Book b1 = new Book();
            Console.WriteLine(b1.password);// This causes an error because a private member is accessible only within its containing class. 

            #endregion
        }
        class Book
        {
            private string password = "secret";
        }
    }
}
