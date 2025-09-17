using System;

namespace Lab2._1
{
    public class Book : LibraryItem
    {
        public string Genre;

        public Book(string title, string author, DateTime publicationDate, string genre)
            : base(title, author, publicationDate)
        {
            Genre = genre;
        }

        public override void Checkout()
        {
            if (Available)
            {
                Available = false;
                Console.WriteLine($"Book '{Title}' checked out.");
            }
            else
            {
                Console.WriteLine($"Book '{Title}' is not available.");
            }
        }

        public override void ReturnItem()
        {
            Available = true;
            Console.WriteLine($"Book '{Title}' returned.");
        }
    }
}
