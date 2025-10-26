using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Storage;
using Windows.Foundation.Collections;


namespace WinZapp
{
    public partial class App : Application
    {
        private Window? _window;

        public App()
        {
            InitializeComponent();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            if (UserIsLoggedIn())
            {
                _window = new MainWindow();
            }
            else
            {
                _window = new LoginWindow();
            }
                _window.Activate();
        }
        private bool UserIsLoggedIn()
        {
            StorageFolder localFolder = ApplicationData.Current.LocalFolder;
            string filePath = System.IO.Path.Combine(localFolder.Path, "token.json");
            bool exists = File.Exists(filePath);
            return exists;
        }
    }
}
