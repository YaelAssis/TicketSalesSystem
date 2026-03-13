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
    /// Interaction logic for SiteManagerPage.xaml
    /// </summary>
    public partial class SiteManagerPage : Page
    {
        
          List<SiteManager> siteManageres = Global.Service.SelectAllSiteManager().ToList();

        public SiteManagerPage()
        {
            InitializeComponent();
            Global.siteManager = siteManageres[0];
            txt.Text = Global.siteManager.FirstName +" " + Global.siteManager.LastName;
        }

        private void menu1_Click(object sender, RoutedEventArgs e)
        {
            
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new PageProduceres());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Global.siteManager = siteManageres[0];
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new PageUpdateSiteManager(siteManageres[0], "UPDATE"));

        }
        private void Button_Click1(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }
    }
}
