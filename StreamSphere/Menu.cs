using System;
using System.Collections.Generic;
using System.Text;

using Spectre.Console;

namespace StreamSphere
{
    internal class Menu
    {
        Title getTitle = new Title();
        bool isRunning = true;
        public void ShowMainMenu()
        {
            while (isRunning)
            {
                var table = new Table()
     .AddColumn("StreamSphere")
     .AddColumn("")
     .AddRow("[green]1. Titlar[/]", "Visa alla titlar")
     .AddRow("[green]2. Serier[/]", "Visa alla serier")
     .AddRow("[green]3. Filmer[/]", "Visa alla filmer")
     .AddRow("[green]4. Skådespelare[/]", "Visa alla skådespelare")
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
                        Console.Clear();
                        break;

                    case 2:
                        getTitle.GetSerieTitle();
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 3:
                        getTitle.GetMovieTitle();
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 4:
                        getTitle.GetActor();
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 5:
                        getTitle.FilterTitle();
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 6:
                        isRunning = false;
                        AnsiConsole.MarkupLine("[bold red]Avslutar....[/]");
                        break;

                    default:
                        AnsiConsole.MarkupLine("[bold red]Felaktig inmatning[/]");
                        break;
                }
            }
        }
    }
}
