using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_03
{
    public class BookFunctions
    {

        public static string GetTitle(Book book)
        {

            if (book is not null) { return $"Title : {book.Title}"; }

            return "not Found ";
                }
        public static string GetAthours(Book book)
        {

            if (book is not null) { return $"Authour :{ string.Join(",", book.Author)}"; }

            return "not Found ";
        }
        public static string GetPrice(Book book)
        {

            if (book is not null) { return $"Price : {book.Price}"; }

            return "not Found ";
        }
    }
}
