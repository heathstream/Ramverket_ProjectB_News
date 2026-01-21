using MauiProjectBNews.Models;
using MauiProjectBNews.Views;
using WinRT.MauiProjectBNewsVtableClasses;

namespace MauiProjectBNews
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            foreach(var category in Enum.GetValues<NewsCategory>())
            {
                var title = category.ToString();
                Items.Add(new ShellContent()
                {
                    Title = title[0].ToString().ToUpper() + title.Substring(1),
                    Route = title,
                    ContentTemplate = new DataTemplate(() => new NewsPage(category))
                });
            }
        }
    }
}
