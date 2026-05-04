using System.Runtime.InteropServices;

namespace project01
{
    internal class Program
    {
        class Movie
        {
            public string Title { get; set; }
            public string Genre { get; set; }
            public int Year { get; set; }
            public int Rating { get; set; }

            public Movie (string title, string genre, int year, int rating)
            {
                Title = title;
                Genre = genre;
                Year = year;
                Rating = rating;
            }
        }
        class User
        {
            public string Name { get; set; }
            public int Age { get; set; }

            public User (string name, int age)
            {
                Name = name;
                Age = age;
                Console.WriteLine("*     Welcome " + Name + "!     *");
            }
        }

        class Review
        {
            public string UserName { get; set; }
            public string MovieTitle { get; set; }
            public string Comment { get; set; }
            public int Rate { get; set; }

            public Review (string userName, string movieTitle, string comment, int rate)
            {
                UserName = userName;
                MovieTitle = movieTitle;
                Comment = comment;
                if (rate >= 1 && rate <= 10)
                    Rate = rate;
                else
                    Rate = 5; // default
            }
        }
        static void Main(string[] args)
        {
            List<Movie> movies = new List<Movie>();
            movies.Add(new Movie("Inception", "Sci-Fi", 2010, 9));
            movies.Add(new Movie("Titanic", "Romance", 1997, 8));
            movies.Add(new Movie("Avengers", "Action", 2012, 10));

            User u1 = new User("Ali", 25);

            Console.WriteLine("Movies:");

            foreach (Movie m in movies)
            {
                Console.WriteLine(m.Title + " - " + m.Rating);
            }


            List<Review> reviews = new List<Review>();

            reviews.Add(new Review("Ali", "Inception", "Great movie!", 10));
            reviews.Add(new Review("Ali", "Titanic", "Very emotional!", 9));
            reviews.Add(new Review("Ali", "Titanic", "Not bad!",4));


            Console.WriteLine("\nReviews:");
            foreach (Review r in reviews)
            {
                Console.WriteLine(r.UserName + " rated " + r.MovieTitle + ": " + r.Rate + " - " + r.Comment);
            }
        }
    }
}
