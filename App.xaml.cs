using System.Windows;
using System.Collections.ObjectModel;

namespace ChatApplication
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var sharedMessages = new ObservableCollection<ChatMessage>();

            var window1 = new MainWindow(sharedMessages, "Yagmur");
            window1.Title = "Chat - Yagmur";
            window1.Show();

            var window2 = new MainWindow(sharedMessages, "Friend");
            window2.Title = "Chat - Friend";
            window2.Left = 800;
            window2.Show();
        }
    }
}