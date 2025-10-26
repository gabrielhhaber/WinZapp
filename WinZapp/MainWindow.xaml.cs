using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.ApplicationModel.Resources;

namespace WinZapp
{
    public sealed partial class MainWindow : Window
    {
        private ResourceLoader loader;
        public MainWindow()
        {
            this.InitializeComponent();
            loader = new ResourceLoader();
            NavViewItemConversations.Content = loader.GetString("Conversations");
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavigationViewItem item)
            {
                switch (item.Tag)
                {
                    case "conversations":
                        ContentFrame.Navigate(typeof(pages.ConversationsPage));
                        break;
                }
            }
        }
    }
}
