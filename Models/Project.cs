namespace MyPortfolio.Models
{
    public class Project
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string Category { get; set; }

        public List<string> Technologies { get; set; }

        public string Status { get; set; }
    }
}
