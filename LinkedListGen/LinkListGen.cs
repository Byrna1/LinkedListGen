using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedListGen
{
    internal class LinkListGen<T> where T:IComparable
    {
        private NodeGen<T> head = null;

        public LinkListGen()
        {
        }
        public void AddToHead(T item)
        {
            NodeGen<T> newNode = new NodeGen<T>(item);
            if (head == null)
            {
                head = newNode;
                return;
            }
            else
            {
                newNode.Next = head;
                head = newNode;
            }
        }
        public string DisplayList()
        {
            NodeGen<T> temp = head;
            string buffer = "";
            while (temp != null)
            {
                buffer = buffer + "\n" + temp.Data;
                temp = temp.Next;
            }
            return buffer;
        }
        public int NumberOfItems()
        {
            NodeGen<T> temp = head;
            int count = 0;
            while (temp != null)
            {
                count++;
                temp = temp.Next;
            }
            return count;
        }
        public bool IsPresentItem(T item)
        {
            NodeGen<T> temp = head;
            while (temp != null)
            {
                if (item.CompareTo(temp.Data) == 0) return true;
                temp = temp.Next;
            }
            return false;
        }
        public void RemoveItem(T item)// remove occurrences of item from the list
        {
            NodeGen<T> temp = head;
            LinkListGen<T> newList = new LinkListGen<T>();
            while (temp != null)
            {
                if (item.CompareTo(temp.Data) != 0) newList.AppendItem(temp.Data);
                temp = temp.Next;
            }
            this.head = newList.head;
        }
        public void AppendItem(T item)
        {
            NodeGen<T> newNode = new NodeGen<T>(item);

            if(head == null)
            {
                head = newNode;
                return;
            }

            NodeGen<T> temp = head;
            while (temp.Next != null)
            {
                temp = temp.Next;
            }
            temp.Next = newNode;
        }
        public void InsertInOrder(T item)
        {
            NodeGen<T> newNode = new NodeGen<T>(item);
            if (head == null)
            {
                head = newNode;
                return;
            }
            NodeGen<T> temp = head;
            NodeGen<T> nextTemp = head.Next;
            if (item.CompareTo(temp.Data) < 0)
            {
                AddToHead(item);
                return;
            }
            while (temp != null)
            {
                if (nextTemp == null)
                {
                    AppendItem(item);
                    return;
                }
                if (item.CompareTo(nextTemp.Data) < 0)
                {
                    temp.Next = newNode;
                    newNode.Next = nextTemp;
                    break;
                }
                temp = temp.Next;
                nextTemp = temp.Next;
            }
        }
        public void Concat(LinkListGen<T> list2)
        {
            NodeGen<T> temp2 = list2.head;
            while (temp2 != null)
            {
                AppendItem(temp2.Data);
                temp2 = temp2.Next;
            }
        }
        public void Copy(LinkListGen<T> list2)
        {
            this.head = list2.head;
        }
        public void Sort()
        {
            NodeGen<T> temp = head;
            LinkListGen<T> newList = new LinkListGen<T>();
            while (temp != null)
            {
                newList.InsertInOrder(temp.Data);
                temp = temp.Next;
            }
            this.head = newList.head;
        }
        public void IntFilter(int x)
        {
            NodeGen<T> prevTemp = head;
            NodeGen<T> nextTemp = head.Next;
            NodeGen<T> temp = head;
            if (head == null)
            {
                Console.WriteLine("No List to filter\n");
                return;
            }
            if (head.Next == null)
            {
                Console.WriteLine("Insufficient list length for filtering\n");
                return;
            }
            nextTemp = nextTemp.Next;
            temp = temp.Next;
            while (temp!=null)
            {
                if (x.CompareTo(temp.Data) > 0)
                {
                    AddToHead((T)temp.Data);
                    prevTemp.Next = nextTemp;
                    temp = prevTemp;
                }
                else
                {
                    prevTemp = prevTemp.Next;
                }
                temp = temp.Next;
                if (nextTemp!= null) nextTemp = nextTemp.Next;
            }
            
        }
    }
}
