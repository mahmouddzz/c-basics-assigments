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

        }
    }
}
