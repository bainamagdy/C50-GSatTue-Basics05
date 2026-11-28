using Microsoft.VisualBasic;
using System.Drawing;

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
            ////Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
            ////Why ?
            //Book b1 = new Book();
            //Console.WriteLine(b1.copiesInStock);//yes it is complies because a internal member is accessible throw the same assemply(the same project)

            #endregion

            #region Q03
            ////Add a public string Title; field to Book. Set it and print it from Main.
            //Book b1 = new Book();
            //b1.Title = "title1";
            //Console.WriteLine(b1.Title);


            #endregion


            #region Q04
            ////Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            ////assign it Genre.Science, and print it.
            //Book b1 = new Book();
            //b1.g1 = Genre.Science;
            //Console.WriteLine(b1.g1);
            #endregion


            #region Q05
            ////Using the Genre enum above, print the underlying int value of
            ////Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            //int value1 = (int)Genre.Fiction;
            //Console.WriteLine(value1);
            //int value2 = (int)Genre.NonFiction;
            //Console.WriteLine(value2);
            //int value3 = (int)Genre.Science;
            //Console.WriteLine(value3);

            #endregion

            #region Q06 
            ////Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Genre g2 = (Genre)genreNumber;
            //Console.WriteLine(g2);
            //another solution with isDefined
            //int genreNumber = 1;
            //if (Enum.IsDefined(typeof(Genre), genreNumber))
            //{
            //    Genre g2 = (Genre)genreNumber;
            //    Console.WriteLine(g2);
            //}


            #endregion

                #region Q07
                ////Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

                //Genre genre = Genre.Fiction;
                //string stringGenre =genre.ToString();
                //Console.WriteLine(stringGenre);

                #endregion

                #region Q08
                // //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
                // //print the result.
                //string  genreText = "Science";
                // Genre genre = Enum.Parse<Genre>(genreText);
                // Console.WriteLine(genre);
                #endregion

                #region Q09
                //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
                //attempt the conversion.Print "Unknown genre" if it fails
                string genreText = "Mystery";
            bool isValid = Enum.TryParse<Genre>(genreText, out Genre genre2);
            if (!isValid) Console.WriteLine("Unknown genre");

            #endregion
        }
     
      
    }
}
