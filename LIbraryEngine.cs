using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_03;

    public delegate string BookDelegate(Book book);


    
    internal class LIbraryEngine
    {

    public static void ProccessBook(List<Book> Blist, BookDelegate fptr)
    {

        foreach (Book book in Blist) { Console.WriteLine(fptr(book)); }
    }



    public static void ProccessBook2(List<Book> Blist,  Func< Book,string>  fptr)
    {

        foreach (Book book in Blist) { Console.WriteLine(fptr(book)); }
    }
}

