namespace MovieSearcher.Models
{
    public class director
    {
        public int dir_id { get; set; }
        public string dir_fname { get; set; }
        public string dir_lname { get; set; }

        public ICollection<movie> movies { get; set; }
    }
}
