using System;
using System.Collections.Generic;
using System.IO;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace login
{
    public class login
    {
        public static void LoginClient(Dictionary<string, string> userdata)
        {
            /// first we will asking user for input
            Console.WriteLine("Can you enter your username: ");
            string username = Console.ReadLine().Trim();

            Console.WriteLine("Can you enter Your Password: ");
            string password = Console.ReadLine().Trim();

            string userFile = $"{username}.txt"; // in this line it will create filename based on entered username

            //Now we will check if file exists for that user or not
            if (File.Exists(userFile))
            {
                string[] filecontent = File.ReadAllLines(userFile); // now this line will read all content from user's own file

                if (filecontent.Length > 0)
                {
                    string[] userdetails = filecontent[0].Split('\t'); // in this line it will split the line using tab just like we saved before

                    if (userdetails.Length == 6)
                    {
                        string savedpassword = userdetails[1].Trim(); //in this line we will getting password from the file and trimming the extra spaces

                        //adding if else condition
                        if (savedpassword == password)
                        {
                            Console.WriteLine($"Congrats you login successfull Welcome in my system: {username}.");

                            bool logedIN = true;
                            while (logedIN)
                            {
                                Console.WriteLine("\n1. Check Your Profile");
                                Console.WriteLine("\n2. Logout");
                                Console.WriteLine("\n PLease choose an option: ");
                                string choice = Console.ReadLine().Trim();

                                if (choice == "1")
                                {
                                    Console.WriteLine("==========YOUR PROFILE============");

                                    Console.WriteLine($"Username: {userdetails[0]}");
                                    Console.WriteLine($"Email: {userdetails[2]}");
                                    Console.WriteLine($"Phone Number: {userdetails[3]}");
                                    Console.WriteLine($"Age: {userdetails[4]}");
                                    Console.WriteLine($"Address: {userdetails[5]}");
                                }
                                else if (choice == "2")
                                {
                                    Console.WriteLine("Loggin out!!!");
                                    Console.WriteLine("Press any key to LOgOUt");
                                    Console.ReadKey();
                                    Console.Clear();
                                    logedIN = false;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Choice");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine(" Incorrect username or password");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine(" Incorrect username or password");
            }
        }
    }
}
