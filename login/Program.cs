using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using login;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace login
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> users = new Dictionary<string, string>();
            bool runs = true;

            while (runs)
            {
                Console.WriteLine("===== Welcome sunderland=====");
                Console.WriteLine("\n1. Register a new account");
                Console.WriteLine("\n2. Login to existing account");
                Console.WriteLine("\n3. Quit");
                Console.WriteLine("\n PLease Choose an Option: ");

                try
                {
                    int input = Convert.ToInt32(Console.ReadLine());


                    if (input == 1)
                    {
                        register.Registeraa(users);
                    }
                    else if (input == 2)
                    {
                        login.LoginClient(users);
                    }
                    else if (input == 3)
                    {
                        Quit.Exit();
                        runs = false; /// stoping the loop
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. please enter 1,2,or 3.");
                    }

                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid Input!!!.. Please enter a number 1,2 or 3)");
                }


                Console.WriteLine(); //// adds a blank line before showing menu again
                
                



            }

        }
    }
}
