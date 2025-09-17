using System;

namespace Lab2._1
{
    public class DVD : LibraryItem
    {
        public int Runtime; // in minutes

        public DVD(string title, string author, DateTime publicationDate, int runtime)
            : base(title, author, publicationDate)
        {
            Runtime = runtime;
        }

        public override void Checkout()
        {
            if (Available)
            {
                Available = false;
                Console.WriteLine($"DVD '{Title}' checked out.");
            }
            else
            {
                Console.WriteLine($"DVD '{Title}' is not available.");
            }
        }

        public override void ReturnItem()
        {
            Available = true;
            Console.WriteLine($"DVD '{Title}' returned.");
        }
    }
}
