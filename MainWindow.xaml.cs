using System;
using System.Windows;
using System.Collections.ObjectModel;

namespace ChatApplication
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<ChatMessage> Messages { get; set; }
        public string MyName { get; set; }

        public MainWindow(ObservableCollection<ChatMessage> sharedList, string name)
        {
            InitializeComponent();
            Messages = sharedList;
            MyName = name;
            ChatBox.ItemsSource = Messages;
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(MessageInput.Text))
            {
                Messages.Add(new ChatMessage
                {
                    Text = $"{MessageInput.Text}",
                    Time = DateTime.Now.ToString("h:mm tt", System.Globalization.CultureInfo.InvariantCulture),
                    SenderName = MyName 
                });

                MessageInput.Clear();
            }
        }
        private void MessageInput_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                SendButton_Click(this, new RoutedEventArgs());
            }
        }
    }
}