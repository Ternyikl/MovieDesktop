using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieDesktop
{
    internal class Statisztika
    {
        private readonly string connectionString;
        private readonly bool mode;

        public Statisztika(bool mode)
        {
            this.connectionString = "Server=localhost;Database=moviedb;User Id=root;Pwd='';";
            this.mode = mode;
        }

        private void ShowErrorAndExit(string message)
        {
            if (mode)
            {
                Console.WriteLine(message);
            }
            else
            {
                System.Windows.MessageBox.Show(message, "Hiba",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
            }

            Environment.Exit(1);
        }

        public List<Movie> ImportData()
        {
            List<Movie> movies = new List<Movie>();
            try
            {
                using(MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = "SELECT * FROM movies";
                    using(MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32("id");
                                string title = reader.GetString("title");
                                string genre = reader.GetString("genre");
                                int year = reader.GetInt32("year");
                                double rating = reader.GetDouble("rating");
                                movies.Add(new Movie(id, title, genre, year, rating));
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                ShowErrorAndExit("Hiba az adatbázis betöltése során: " + ex.Message);
            }
            catch (Exception ex)
            {
                ShowErrorAndExit("Nem az adatbázis köthető hiba történt: " + ex.Message);
            }
            return movies;
        }


        public double MoviesAvgRating(List<Movie> movies)
        {
            return movies.Average(x => x.Rating);
        }

        public Movie MovieWithHighestRating(List<Movie> movies)
        {
            return movies.OrderByDescending(x => x.Rating).First();
        }

        public int MoviesAfter2000(List<Movie> movies)
        {
            return movies.Count(x => x.Year > 2000);
        }

        public void SelectedYear(List<Movie> movies)
        {
            Console.Write("Adjon meg egy évszámot: ");
            string yearInput = Console.ReadLine();

            if(int.TryParse(yearInput, out int year))
            {
                var moviesInYear = movies.Where(x => x.Year == year).ToList();
                if (moviesInYear.Count > 0)
                {
                    Console.WriteLine($"A {year}-ben készült filmek:");
                    foreach (var movie in moviesInYear)
                    {
                        Console.WriteLine(movie.ToString());
                    }
                }
                else
                {
                    Console.WriteLine($"Nincs film a {year}-ben.");
                }
            }
            else
            {
                Console.WriteLine("Érvénytelen évszám.");
            }
        }

        public void UpdateMovie(Movie movie)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE movies SET title = @title, genre = @genre, year = @year, rating = @rating WHERE id = @id";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@title", movie.Title);
                        command.Parameters.AddWithValue("@genre", movie.Genre);
                        command.Parameters.AddWithValue("@year", movie.Year);
                        command.Parameters.AddWithValue("@rating", movie.Rating);
                        command.Parameters.AddWithValue("@id", movie.Id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex)
            {
                ShowErrorAndExit("Hiba az adatbázis módosítása során: " + ex.Message);
            }
            catch (Exception ex)
            {
                ShowErrorAndExit("Nem az adatbázis köthető hiba történt: " + ex.Message);
            }
        }
    }
}
