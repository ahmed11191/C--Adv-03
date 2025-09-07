namespace C__Adv_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
          List<Book> books = new List<Book>();

            {
                new Book("978-3-16-148410-0", "C# Programming", new[] { "John Doe", "Jane Smith" }, new DateTime(2020, 1, 1), 29.99m);

                new Book("978-1-23-456789-7", "Advanced C# Techniques", new[] { "Alice Johnson" }, new DateTime(2021, 5, 15), 39.99m);

                new Book("978-0-12-345678-9", "C# for Beginners", new[] { "Bob Brown" }, new DateTime(2019, 3, 10), 19.99m);
            };
            

            BookDelegate titleDelegate = BookFunctions.GetTitle;
            BookDelegate authorsDelegate = BookFunctions.GetAthours;
            BookDelegate priceDelegate = BookFunctions.GetPrice;

            LIbraryEngine.ProccessBook2(books, priceDelegate);


            Func<Book, string> titleFunc = BookFunctions.GetTitle;
     

            LIbraryEngine.ProccessBook2(books, delegate (Book b) { return b.ISBN; });

            LIbraryEngine.ProccessBook2(books, b => $"Publication Date : {b.PublicationData}");


        }
    }
}
