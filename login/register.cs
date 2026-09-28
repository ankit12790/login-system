using System;
using System.Collections.Generic;
using System.IO; /// i added this to use FileReadAllines method which read the text file line by line and pass to array
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace login
{
    public class register
    {
        public static void Registeraa(Dictionary<string, string> users)
        {
            Console.WriteLine("Enter your Username: ");
            String Newuser = Console.ReadLine();


            //adding if else logic
            // adding if else logic
            if (users.ContainsKey(Newuser)) //// it checks where the username is already taken or not
            {
                Console.WriteLine("Sorry!!!!!!!! Username already exists.");
            }
            else if (File.Exists($"{Newuser}.txt")) // this line checks if a file already exists for that username
            {
                Console.WriteLine("The username you typed is already taken. Please try another one.");
            }
            else
            {
                Console.WriteLine("Enter a Password");
                string newpw = Console.ReadLine();

                //checking more with another if condition

                if (newpw.Length<10)
                {
                    Console.WriteLine("password must contain 10 character at least");
                }
                else
                {
                    //checking if password is common or not using array and lopp and if condition

                    string[] similar = File.ReadAllLines("passwords.txt");          // it reads all the line of common password and pass to array 
                                                                             // i can use File.ReadLines too but it checks in IEnumerable way but if i want to convert it in to array i can also do that by 
                                                           //IEnumerable<string>(string because we assuming our all common password in string so) similar = File.ReadLines("password.txt).ToArray();
                    bool firstcheck = false;

                    foreach (string common in similar )
                    {
                        if ( newpw == common)
                        {
                            firstcheck = true;
                            break;
                        }
                    }
                    /// now final check before saving any data

                    if (firstcheck)
                    {
                        Console.WriteLine("This password is too weak. Please choose a different and add some special character, uppercase and lowercase too");
                       
                    }
                    else
                    {
                        users[Newuser] = newpw;


                        Console.WriteLine("\n============================================================ ");
                        Console.WriteLine("\n Please FillUp Your Personal Information Sunderland");
                        Console.WriteLine("\n============================================================");
                        Console.WriteLine("\n Enter you Email: ");
                        string E = Console.ReadLine().Trim();
                        Console.WriteLine("\n Enter your Phone Number: ");
                        string p = Console.ReadLine().Trim();
                        Console.WriteLine("\n Enter Your Age: ");
                        string A = Console.ReadLine().Trim();
                        Console.WriteLine("\n Enter your Address: ");
                        string Ad = Console.ReadLine().Trim();


                        string userFile = $"{Newuser}.txt"; // in this line it will create file named after username enter
                        string userInfo = $"{Newuser}\t{newpw}\t{E}\t{p}\t{A}\t{Ad}";
                        File.WriteAllText(userFile, userInfo); // and in this line it will write the user's data to their own filename

                        Console.WriteLine("Account registered successfully!!");
                        Console.WriteLine("Press any key to return on main menu");
                        Console.ReadKey();
                        Console.Clear();
                    }
                        
                }
               
            }

        }
    }
}
