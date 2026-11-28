namespace C50_GSatTue_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            ////Add a private string password = "secret"; field to a Book class. Try to print it from Main
            ////(outside the class). What happens, and why?
            //Book b1 = new Book();
            //Console.WriteLine(b1.password);// This causes an error because a private member is accessible only within its containing class. 

            #endregion

            #region Q02
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
            //Why ?
            Book b1 = new Book();
            Console.WriteLine(b1.copiesInStock);//yes it is complies because a internal member is accessible throw the same assemply(the same project)

            #endregion
        }
        class Book
        {
            private string password = "secret";
            internal int copiesInStock = 5;

        }
    }
}
