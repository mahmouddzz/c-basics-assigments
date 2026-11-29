using Microsoft.VisualBasic;
using System.Drawing;

namespace Session_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01

            
            //Try to print it from Main(outside the class). What happens, and why?

            Book book1 = new Book();

            //Console.WriteLine(book.password); // This will cause a compile-time error

            #endregion

            #region Question 02

            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why ?

            Book book2 = new Book();

            Console.WriteLine(book2.copiesInStock); // This will compile successfully because the copiesInstock is am internal

            #endregion

            #region Question 03

            //Set it and print it from Main.

            Book book3 = new Book();
            book3.Title = "The Great Gatsby";
            Console.WriteLine(book3.Title);


            #endregion

            #region Question 04

            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it.

            //print the Genre property of the book
            Book book4 = new Book();
            book4.Category = Genre.Science;
            Console.WriteLine(book4.Category);


            #endregion

            #region Question 05

            //Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int

            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            #endregion

            #region Question 06

            //Given int genreNumber = 1;, cast it into a Genre value and print the result.


            int genreNumber = 1;

            Genre genre = (Genre)genreNumber;

            Console.WriteLine(genre);               // Output: NonFiction


            #endregion

            #region Question 07 

            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

            string genreString = Genre.Fiction.ToString();
            Console.WriteLine(genreString);

            #endregion

            #region Question 08

            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result. 

            string genreText = "Science";

            Genre genre2= (Genre)Enum.Parse(typeof(Genre), genreText);

            Console.WriteLine(genre2);


            #endregion

            #region Question 09

            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion.Print "Unknown genre" if it fails.

            string genreText3 = "Mystery";

            if (Enum.TryParse<Genre>(genreText3, out Genre result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }


            #endregion

        }
    }
}
