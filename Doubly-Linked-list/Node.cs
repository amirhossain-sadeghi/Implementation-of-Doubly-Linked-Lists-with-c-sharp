using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doubly_Linked_list
{
    internal class Node
    {
        public static Node start;

        public int data;
        public Node next;
        public Node previous;


        public static void Add_node_to_end(int Item)
        {
            Node n1 = new Node();
            n1.data = Item;
            if (start == null)
            {
                start = n1;
                n1.next = null;
                n1.previous = null;
            }
            else
            {
                Node p = start;
                while (p.next != null)
                {
                    p = p.next;
                }
                p.next = n1;
                n1.previous = p;
                n1.next = null;
            }
        }
        public static string Delete_last_node()
        {
            if (start == null)
            {
                return "List is empty";
            }
            else if (start !=null && start.next == null)
            {
                return "<! Your list has only one member !>";
            }
            else
            {
                Node p = start;
                while (p.next !=null)
                {
                    p = p.next;
                }
                p.previous.next = null;
                p.previous = null;
                return $"last member is = {p.data}\n<! The last member of the list was deleted !>";
            }
        }
        public static string Find_item(int item)
        {
            bool status = false;
            if (start == null)
            {
                return "<! List is empty !>";
            }
            else
            {
                Node p = start;
                while(p != null)
                {
                    if (p.data == item)
                    {
                        status = true;
                        break;
                    }
                    else
                    {
                        p = p.next;
                    }
                }
                if (status == true)
                {
                    return $"<! found it !>\n data = {p.data}";
                }
                else
                {
                    return "No member exists";
                }
            }
        }
        public static List<int> Show_all_data()
        {
            if (start == null)
            {
                return null;
            }
            else
            {
                List<int> data = new List<int>();
                Node p = start;
                while (p != null)
                {
                    data.Add(p.data);
                    p = p.next;
                }
                return data;
            }
        }
    }
}
