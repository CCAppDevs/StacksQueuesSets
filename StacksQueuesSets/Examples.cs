using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StacksQueuesSets
{
    internal class Examples
    {
        public void example()
        {
            // "Array style collections/lists"

            // Linked List (like our own class from earlier)
            LinkedList<string> bbqlist = new LinkedList<string>();
            bbqlist.AddLast("Chips");
            bbqlist.AddLast("Potato Salad");
            bbqlist.AddLast("Burgers");

            Console.WriteLine("BBQ List Contents:");
            foreach (var item in bbqlist)
            {
                Console.WriteLine(item);
            }


            // Queues - FIFO
            Queue<string> queue = new Queue<string>();
            queue.Enqueue("Mike");
            queue.Enqueue("Alice");
            queue.Enqueue("Amy");

            int count = queue.Count(); // can't use count as an upper bounds because we are removing elements each time
            Console.WriteLine("\n\nQueue Contents");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(queue.Dequeue());
            }


            // Stack - LIFO
            Stack<string> stack = new Stack<string>();
            stack.Push("Mike");
            stack.Push("Alice");
            stack.Push("Amy");

            count = stack.Count(); // can't use count as upper bounds because we are removing elements each time
            Console.WriteLine("\n\nStack Contents");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(stack.Pop());
            }


            // Set-type collections (not like arrays, no index, uses keys instead of numerical indexes)


            // HashSet - Keeps unique values in an unsorted collection (no indexes)
            HashSet<string> uniqueNames = new HashSet<string>();

            uniqueNames.Add("Mike");
            uniqueNames.Add("Alice");
            uniqueNames.Add("Amy");
            // other processing happens here
            uniqueNames.Add("Mike");
            uniqueNames.Add("Alice");
            uniqueNames.Add("Amy");
            uniqueNames.Add("Tom");

            Console.WriteLine("\n\nHashSet Contents");
            foreach (var item in uniqueNames)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine($"\n\nChecking for existence of Mike using a hashset: {uniqueNames.Contains("Mike")}");




            // key-value types
            Console.WriteLine("\n\nCreating a Hashtable using showing what file extensions are opened by what programs.\n");
            Hashtable opensWith = new Hashtable(); // depricated, use Dictionary

            /*
             * 
             */

            opensWith.Add(".txt", "notepad.exe");
            opensWith.Add(".png", "paint.exe");
            opensWith.Add(".html", "chrome.exe");
            opensWith.Add(".jpg", "paint.exe");
            opensWith.Add("broken", new ApplicationException());

            Console.WriteLine($".html files are opened in {opensWith[".html"]}");
            Console.WriteLine($".txt files are opened in {opensWith[".txt"]}");
            Console.WriteLine($".png files are opened in {opensWith[".png"]}");
            Console.WriteLine($".jpg files are opened in {opensWith[".jpg"]}");
            Console.WriteLine($"broken files are opened in {opensWith["broken"]}");






            // Modern version, useful with linq and using any data type we specify
            Dictionary<string, bool> attendance = new Dictionary<string, bool>();
            attendance.Add("Jesse", true);
            attendance.Add("Sarah", true);
            attendance.Add("Ashton", false);

            Console.WriteLine($"\n\nGetting all people who attended college in my family.");
            var attendedCollege = attendance.Where(person => person.Value == true).ToList();

            foreach (var person in attendedCollege)
            {
                Console.WriteLine(person.Key);
            }

        }
    }
}
