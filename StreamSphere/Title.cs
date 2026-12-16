using Microsoft.EntityFrameworkCore;
using Spectre.Console;
using StreamSphere.Data;
using StreamSphere.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace StreamSphere
{
    internal class Title
    {
        public void GetAllTitles()
        {
            using var context = new StreamSphereDbContext();

            var title = context.Movies.ToList();

            var table = new Table()
.AddColumn("[bold]ID[/]")
.AddColumn("[bold]Titel[/]");

            foreach (var t in title)
            {
                table.AddRow(t.MovieId.ToString(), t.Title);
            }
            AnsiConsole.Write(table);

            var seriesTitle = context.Series.ToList();
            var tableSeries = new Table()

            .AddColumn("[bold]ID[/]")
.AddColumn("[bold]Titel[/]");
            foreach (var s in seriesTitle)
            {
                tableSeries.AddRow(s.SeriesId.ToString(), s.Title);
            }
            AnsiConsole.Write(tableSeries);

        }
        public void GetMovieTitle()
        {
            using var context = new StreamSphereDbContext();

            var title = context.Movies.ToList();

            var table = new Table()

    .AddColumn("[bold]Movies[/]");

            foreach (var t in title)
            {
                table.AddRow(t.Title);
            }
            AnsiConsole.Write(table);
        }
        public void GetSerieTitle()
        {
            using var context = new StreamSphereDbContext();
            var seriesTitle = context.Series.ToList();

            var tableSeries = new Table()

       .AddColumn("[bold]Series[/]");

            foreach (var s in seriesTitle)
            {
                tableSeries.AddRow(s.Title);
            }
            AnsiConsole.Write(tableSeries);
        }
        public void GetActor()
        {
            using var context = new StreamSphereDbContext();

            var actor = context.Actors.ToList();

            var table = new Table()

.AddColumn("[bold]Actors[/]");

            foreach (var a in actor)
            {
                table.AddRow($"{a.FirstName} {a.LastName}");
            }
            AnsiConsole.Write(table);

        }
        public void FilterTitle()
        {
            using var context = new StreamSphereDbContext();

            var genre = context.Genres.ToList();

            var table = new Table()

.AddColumn("[bold]Genres[/]");

            foreach (var g in genre)
            {
                table.AddRow($"{g.GenreId}. {g.Category}");
            }
            AnsiConsole.Write(table);

            Console.WriteLine("Vänligen välj en genre");

            int.TryParse(Console.ReadLine(), out int userInput);

            var filteredMovies = context.Movies.Where(Movie => Movie.GenreId == userInput).ToList();

            var filteredTable = new Table()

.AddColumn("[bold]Movies[/]");

            foreach (var m in filteredMovies)
            {
                filteredTable.AddRow(m.Title);
            }
            AnsiConsole.Write(filteredTable);
        }
    }
}
