/*
 * Capture the information about each guest (assume at least one guest and unknown max)
 * Info to capture: first name, last name, message to the host
 * Once done, loop through each guest and print their info
 */

using ConsoleUI;
using GuestBookLibrary;
using GuestBookLibrary.Models;

ConsoleLogic.WelcomeUser();

List<GuestModel> guests = ConsoleLogic.GetGuests();

ConsoleLogic.PrintGuestInfo(guests);

ConsoleLogic.GoodbyeUser();

Console.ReadLine();