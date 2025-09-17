using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab2._1
{
    public class LibraryCatalog
    {
        private List<LibraryItem> items = new List<LibraryItem>();

        public void AddItem(LibraryItem item)
        {
            items.Add(item);
        }

        public List<LibraryItem> FindItem(string keyword)
        {
            var matches = items.Where(i => i.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                                           i.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            if (matches.Count == 0)
            {
                Console.WriteLine("No items found.");
            }
            else
            {
                foreach (var item in matches)
                {
                    Console.WriteLine($"Title: {item.Title}, Author: {item.Author}, Available: {item.Available}");
                }
            }
            return matches;
        }

        public void DisplayItems()
        {
            foreach (var item in items)
            {
                string type = item is Book ? "Book" : item is DVD ? "DVD" : "Item";
                Console.WriteLine($"Type: {type}, Title: {item.Title}, Author: {item.Author}, Available: {item.Available}");    
            }
        }
    }
}
