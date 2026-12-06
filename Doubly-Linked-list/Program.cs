using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doubly_Linked_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Node.Add_node_to_end(20);
            Random rnd = new Random();
            for (int i = 0; i < 100; i++)
            {
                int create_data = rnd.Next(1,200);
                Node.Add_node_to_end(create_data);
            }
            IEnumerable<int> data = Node.Show_all_data();
            IEnumerator<int> Show = data.GetEnumerator();
            while (Show.MoveNext())
            {
                Console.WriteLine(Show.Current);
            }
            Console.WriteLine("-----------------------------");
            Console.WriteLine(Node.Find_item(Node.start.next.data));
        }
    }
}
