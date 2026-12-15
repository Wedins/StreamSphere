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
                //Console.WriteLine("\n1. Visa alla titlar" +
                //    "\n2. Visa serier" +
                //    "\n3. Visa filmer" +
                //    "\n4. Visa skådespelare " +
                //    "\n5. Avsluta");

                var table = new Table()
     .AddColumn("StreamSphere")
     .AddColumn("Hollywood")
     .AddRow("[green]1. Titlar[/]", "Visa alla titlar")
     .AddRow("[green]2. Serier[/]", "Visa alla serier")
     .AddRow("[green]3. Filmer[/]", "Visa alla filmer")
     .AddRow("[green]4. SKådespelare[/]", "Visa alla skådespelare")
     .AddRow("[green]5. Filtera[/]", "Filtera titlar")
    .AddRow("[red]6. Avsluta[/]", "");
                AnsiConsole.Write(table);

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
                        getTitle.FilterTitle();
                        break;

                    case 6:
                        isRunning = false;
                        AnsiConsole.MarkupLine("[bold red]Avslutar....[/]");
                        break;

                    default:
                        Console.WriteLine("Felaktig inamtning");
                        break;
                }
            }
        }
    }
}
