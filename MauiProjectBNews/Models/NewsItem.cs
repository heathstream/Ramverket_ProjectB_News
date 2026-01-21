namespace MauiProjectBNews.Models
{
    public class NewsItem
    {
        public DateTime DateTime { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string UrlToImage { get; set; }
        public int? TimeToRead { get; set; }

        private TimeSpan _timeSince => (DateTime.Today - DateTime);
        public string TimeSinceString =>
            _timeSince.TotalDays >= 2 ? $"{(int)_timeSince.TotalDays} days ago" :
            _timeSince.TotalDays >= 1 ? $"{(int)_timeSince.TotalDays} day ago" :
            _timeSince.TotalHours >= 1 ? $"{(int)_timeSince.TotalHours} hours ago" :
            $"{(int)_timeSince.TotalMinutes} minutes ago";

    }
}
