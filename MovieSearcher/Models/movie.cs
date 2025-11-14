namespace MovieSearcher.Models
{
    public class movie
    {
        public int mov_id { get; set; }
        public string mov_title { get; set; }
        public string mov_year { get; set; }
        public string mov_time { get; set; }
        public string mov_lang { get; set; }
        public string mov_dt_rel { get; set; }
        public string mov_rel_country { get; set; }
        public ICollection<director> directors { get; set; }

    }
}
