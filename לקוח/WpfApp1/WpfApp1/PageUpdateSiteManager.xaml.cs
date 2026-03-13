using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.ServiceReference1;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for PageUpdateSiteManager.xaml
    /// </summary>
    public partial class PageUpdateSiteManager : Page
    {
        string status;
        SiteManager si;
        public PageUpdateSiteManager(SiteManager si, string status)
        {
            InitializeComponent();
            this.si = si;
            this.status = status;
            this.DataContext = this.si;
            
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            this.DataContext = null;
            this.DataContext = si;

            if (status == "UPDATE")
            {
                Global.Service.UpdateSiteManager(si);

            }
            NavigationService n = NavigationService.GetNavigationService(this);
            n.GoBack();
        }

        private void txtEmail_TextChanged(object sender, TextChangedEventArgs e)
        {
            string email = txtEmail.Text;

            if (email.Contains("@"))
            {

                ErrorTextBlock.Visibility = Visibility.Collapsed;
            }
            else
            {

                ErrorTextBlock.Visibility = Visibility.Visible;
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }
    }
}
