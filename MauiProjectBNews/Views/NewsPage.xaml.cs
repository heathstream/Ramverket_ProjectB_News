using MauiProjectBNews.Models;
using MauiProjectBNews.Models.SampleData;
using MauiProjectBNews.Services;

namespace MauiProjectBNews.Views
{
    public partial class NewsPage : ContentPage
    {
        private NewsService _newsService;

        private NewsCategory _category;
        public string CategoryName => _category.ToString().ToUpper().First() + _category.ToString().Substring(1);
        public News News { get; private set; }

        public NewsPage(NewsCategory category)
        {
            InitializeComponent();

            _category = category;
            _newsService = new NewsService();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            Title = $"Latest {CategoryName} News";

            MainThread.BeginInvokeOnMainThread(async () => await LoadNews());
        }

        private async Task LoadNews()
        {
            try
            {
                News = await _newsService.GetNewsAsync(_category);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"There was an error retrieving news data:\n{ex.Message}\nTry again by refreshing the page.", "OK");
            }
            BindingContext = this;
            NewsList.ItemsSource = News.Articles;
        }

        private async void RefreshButton_Clicked(object sender, EventArgs e)
        {
            await LoadNews();
        }

        private async void NewsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = e.CurrentSelection.FirstOrDefault();
            if (selectedItem is NewsItem article)
                await Navigation.PushAsync(new ArticleView(article.Url));
        }
    }
}
