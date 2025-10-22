using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedListGen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkListGen<int> testList = new LinkListGen<int>();

           
            testList.AppendItem(11);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(12);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(2);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(11);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(2);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(2);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(11);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(4);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(7);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(11);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(9);
            Console.WriteLine(testList.DisplayList());
            testList.AppendItem(3);
            Console.WriteLine(testList.DisplayList());


            testList.IntFilter(10);
            Console.WriteLine(testList.DisplayList());

            //LinkListGen<string> testList2 = new LinkListGen<string>();

            //testList2.AddToHead("egg");
            //testList2.AddToHead("egg");
            //testList2.AddToHead("egg");
            //testList2.AddToHead("egg");
            //testList2.AddToHead("potao");
            //testList2.AddToHead("egg");
            //testList2.AddToHead("egg");

            //Console.WriteLine(testList2.DisplayList());
            //if (testList2.IsPresentItem("potato")) Console.WriteLine("Present");
            //else Console.WriteLine("Not present");

            Console.ReadKey();
        }
    }
}
