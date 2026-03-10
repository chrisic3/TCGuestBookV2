using GuestBookLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleUI
{
    internal class ConsoleLogic
    {
        public static void WelcomeUser()
        {
            Console.WriteLine("Welcome to our Guest Book!");
            Console.WriteLine("-------------------------------------");
            //Console.ReadLine();
        }

        public static void GoodbyeUser()
        {
            //Console.WriteLine();
            Console.WriteLine("\nThank you for using our Guest Book.");
            Console.WriteLine("Goodbye");
        }

        public static List<GuestModel> GetGuests()
        {
            List<GuestModel> guests = new List<GuestModel>();
            bool isDone = false;

            do
            {
                Console.WriteLine();

                string firstName = GetInput("What is your first name: ");
                string lastName = GetInput("What is your last name: ");
                string messageToHost = GetInput("What is your message to the host: ");

                GuestModel guest = new GuestModel(firstName, lastName, messageToHost);

                guests.Add(guest);

                Console.Write("\nAre there more guests to add? (y/n): ");
                string moreGuests = Console.ReadLine();

                if (moreGuests.ToLower() != "y")
                {
                    isDone = true;
                }
            } while (!isDone);

            return guests;
        }

        private static string GetInput(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        public static void PrintGuestInfo(List<GuestModel> guests)
        {
            Console.WriteLine();

            foreach (GuestModel guest in guests) 
            {
                Console.WriteLine(guest.GuestInfo);
            }
        }
    }
}
