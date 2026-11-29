using System;
using System.Collections.Generic;
using System.Text;

namespace Session_05
{
    internal class Book
    {

       // Add a private string password = "secret"; field to a Book class.
        private string password = "secret";

        //-------------------------------------------------------------------

        // Added internal field 
        internal int copiesInStock = 5;

        //-------------------------------------------------------------------

        //Add a public string Title; field to Book.
        public string Title { get; set; }

        //-------------------------------------------------------------------

        //Add a Genre property to Book
        public Genre Category { get; set; }
    }


}
