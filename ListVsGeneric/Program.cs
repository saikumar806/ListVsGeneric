using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListVsGeneric
{
    /*
     * Normal List : 
     * ArrayList:
     * Under Namespace System.Collections.
     * it is not type safe (stores objects)
     * Performance slower due to boxing and unboxing.
     * can store mixed types 
     * 
     * Generic List:
     * List<T>:
     * Under namespace System.Collection.Generic
     * it is type safe (stores specific type T)
     * Faster and more efficient
     * Strongly typed ,better for structured data.
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList list= new ArrayList();
            list.Add(1);//int
            list.Add("Rajesh");//string
            list.Add(3.14);//double
            //foreach (int i in list)
            //{
            //    Console.WriteLine(i);
            //}
            int num = (int)list[0];
            Console.WriteLine(num);

            List<string> names=new List<string>();
            names.Add("Raj");
            names.Add("Rajesh");
            names.Add("Ganesh");
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
           string firstname=names[0];
            Console.WriteLine(firstname);
           
        }
    }
}
