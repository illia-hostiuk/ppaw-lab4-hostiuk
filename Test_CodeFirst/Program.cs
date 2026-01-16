using Repository_CodeFirst.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_CodeFirst
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new AppDbContext())
            {
                foreach (var user in context.Users)
                {
                    Console.WriteLine($"User: {user.Username}, Email: {user.Email}");
                }

                Console.WriteLine("----- CONTENT -----");

                foreach (var content in context.Contents)
                {
                    Console.WriteLine($"Title: {content.Title}");
                }
            }

            Console.ReadLine();
        }
    }
}
