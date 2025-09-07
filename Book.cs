using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_03
{
    public class Book
    {

        public Book(string iSBN, string title ,string[] athour,DateTime publicationData, decimal price )
            {
            ISBN = iSBN;
            Title = title;
            Author = athour;
            PublicationData=publicationData;
            Price = price;  

            }
    
        public string   ISBN { get; set; }

        public  string  Title { get; set; }

        public string[] Author {  get; set; }
        

        public DateTime PublicationData {  get; set; }

        public decimal Price {  get; set; }

     

      public override string ToString() {

            return $"ISBN : {ISBN}, Title : {Title} ,Authour :{string.Join(",", Author)}" +
                $" ,PublicationData : {PublicationData.ToString()},Price : {Price} ";
        }
    } 
}
