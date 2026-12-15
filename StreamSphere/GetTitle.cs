using Microsoft.EntityFrameworkCore;
using StreamSphere.Data;
using StreamSphere.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace StreamSphere
{
    internal class GetTitle
    {
        public void GetAllTitles()
        {
            using var context = new StreamSphereDbContext();

            var title = context.Movies.ToList();

            foreach (var t in title)
            {
                Console.WriteLine($"Movies : {t.MovieId} {t.Title}");
            }

            Console.WriteLine("-------------------------------");
            var seriesTitle = context.Series.ToList();

            foreach (var s in seriesTitle)
            {
                Console.WriteLine($"Series : {s.SeriesId} {s.Title}");
            }
            Console.WriteLine("---------------------------------");
        }

        public void GetMovieTitle()
        {
            using var context = new StreamSphereDbContext();

            var title = context.Movies.ToList();

            foreach (var t in title)
            {
                Console.WriteLine($"Movies : {t.Title}");
            }
        }
        public void GetSerieTitle()
        {
            using var context = new StreamSphereDbContext();
            var seriesTitle = context.Series.ToList();

            foreach (var s in seriesTitle)
            {
                Console.WriteLine($"Series : {s.Title}");
            }
        }
        public void GetActor()
        {
            using var context = new StreamSphereDbContext();

            var actor = context.Actors.ToList();

            foreach(var a in actor)
            {
                Console.WriteLine($"Actors : {a.FirstName} {a.LastName}");
            }
        }
        public void FilterTitle()
        {
            using var context = new StreamSphereDbContext();

            //var filteredMovies = context.Movies.ToList();
            //var filteredMovies = context.Movies.OrderBy(Movie => Movie.ReleaseDate).ToList();

            var genre = context.Genres.ToList();

            foreach(var g in genre)
            {
                Console.WriteLine($"{g.GenreId}. {g.Category}");
            }

            Console.WriteLine("Vilken genre väljer du?????????");

            int.TryParse(Console.ReadLine(), out int userInput);


            var filteredMovies = context.Movies.Where(Movie => Movie.GenreId == userInput
            ).ToList();

            foreach (var m in filteredMovies)
            {
                Console.WriteLine(m.Title);
            }
        }

    }
}
