using System;
using System.Collections.Generic;
using System.Text;

using Spectre.Console;

namespace StreamSphere
{
    internal class Menu
    {
        GetTitle getTitle = new GetTitle();
        bool isRunning = true;

        public void ShowMainMenu()
        {
            while (isRunning)
            {
                Console.WriteLine("\n1. Visa alla titlar" +
                    "\n2. Visa serier" +
                    "\n3. Visa filmer" +
                    "\n4. Visa skådespelare " +
                    "\n5. Avsluta");

                int userInput;

                int.TryParse(Console.ReadLine(), out userInput);
                Console.Clear();
                switch (userInput)
                {
                    case 1:
                        getTitle.GetAllTitles();
                        Console.ReadKey();
                        break;

                    case 2:
                        getTitle.GetSerieTitle();
                        Console.ReadKey();
                        break;

                    case 3:
                        getTitle.GetMovieTitle();
                        Console.ReadKey();
                        break;

                    case 4:
                        getTitle.GetActor();
                        Console.ReadKey();
                        break;

                    case 5:
                        isRunning = false;
                        Console.WriteLine("Avslutar...");
                        break;

                    default:
                        Console.WriteLine("Felaktig inamtning");
                        break;
                }
            }
        }
    }
}
