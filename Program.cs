using System;

namespace Lab2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var catalog = new LibraryCatalog();

            var book1 = new Book("The Hobbit", "J.R.R. Tolkien", new DateTime(1937, 9, 21), "Fantasy");
            var dvd1 = new DVD("Inception", "Christopher Nolan", new DateTime(2010, 7, 16), 148);
            var book2 = new Book("1984", "George Orwell", new DateTime(1949, 6, 8), "Dystopian");
            var dvd2 = new DVD("The Matrix", "The Wachowskis", new DateTime(1999, 3, 31), 136);
            catalog.AddItem(book1);
            catalog.AddItem(dvd1);
            catalog.AddItem(book2);
            catalog.AddItem(dvd2);

            while (true)
            {
                Console.WriteLine("\nLibrary Catalog:");
                catalog.DisplayItems();
                Console.WriteLine("\nOptions: 1=Find 2=Checkout 3=Return 4=Exit");
                Console.Write("Choose option: ");
                var opt = Console.ReadLine();
                if (opt == "4") break;

                if (opt == "1")
                {
                    Console.Write("Enter keyword: ");
                    var keyword = Console.ReadLine();
                    catalog.FindItem(keyword ?? "");
                }
                else if (opt == "2" || opt == "3")
                {
                    Console.Write("Enter exact title: ");
                    var title = Console.ReadLine();
                    var items = catalog.FindItem(title ?? "");
                    if (items.Count == 0) continue;
                    var item = items.Find(i => i.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
                    if (item == null) continue;
                    if (opt == "2") item.Checkout();
                    else item.ReturnItem();
                }
            }
        }
    }
}
