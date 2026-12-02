using System;
using System.Windows;
using Sherov_CulturalCenterAuth_6.Pages;

namespace Sherov_CulturalCenterAuth_6
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            mainFrame.Navigate(new AuthoPage());
        }

        private void btnBackClick(object sender, RoutedEventArgs e)
        {
            if (mainFrame.CanGoBack)
            {
                mainFrame.GoBack();
            }
        }

        private void mainFrameContentRendered(object sender, EventArgs e)
        {
            if (mainFrame.CanGoBack)
                btnBack.Visibility = Visibility.Visible;
            else
                btnBack.Visibility = Visibility.Hidden;
        }
    }
}