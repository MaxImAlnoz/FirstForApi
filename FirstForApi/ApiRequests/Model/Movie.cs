using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FirstForApi.ApiRequests.Model
{
    public class Movie
    {
        public int Movie_Id { get; set; }
        public string Name_Movie { get; set; }
        public string Description { get; set; }
        public DateTime Movie_Date { get; set; }
        public double? AverageRate { get; set; }
        public int? TotalScore { get; set; }
        public int? VotesCount { get; set; }

        public int Genre_Id { get; set; }
        public Genre Genre { get; set; }
    }

    public class MovieListResponse
    {
        public bool status { set; get; }
        public List<Movie> movie { get; set; }
    }
}
