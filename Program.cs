using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parameter_less_Constructor
{

    class clsPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }
        
        public string Phone { get; set; }
      public clsPerson ()
        {
            Name = "Empty";
            Age = 0;
            Phone = "000-000-0000";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            clsPerson p = new clsPerson();
            Console.WriteLine($"Name: {p.Name}, Age: {p.Age}, Phone: {p.Phone}");
            Console.ReadLine();
        }
    }
}
