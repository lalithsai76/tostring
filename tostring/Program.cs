using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tostring
{/*.ToString():-
  * After using this we have override  the method,so that we can display the data.
  */
    class emp    
    {
        public string Fname;
        public string Lname;
        public override string ToString()
        {
            return Fname+" "+Lname;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            emp obj = new emp();
            obj.Fname = "surya";
            obj.Lname = "sai";
            Console.WriteLine(obj.ToString());


        }
    }
}
