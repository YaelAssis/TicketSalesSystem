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
using System.Xml.Linq;
using WpfApp1.ServiceReference1;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for AllEvents.xaml
    /// </summary>
    public partial class AllEvents : Page
    {
        List<Event> events;
        UserControl2[] arr;
        List<Event> lstevent;
        DateTime today = DateTime.Today;

        public AllEvents()
        {
            InitializeComponent();
            events = Global.Service.SelectAllEvent().Where(e => e.EventDate >= today).ToList();
            Cc();
          

            


        }

        private void btnSiteManager_Click(object sender, RoutedEventArgs e)
        {
            List<SiteManager> siteManagers = Global.Service.SelectAllSiteManager().ToList();
            NewSiteManager n =new NewSiteManager(siteManagers[0]);
            n.ShowDialog();
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new SiteManagerPage());

        }
        public void Cc()
        {
            arr = new UserControl2[events.Count];
            for (int i = 0; i < arr.Length; i++)
            {
                   
                        arr[i] = new UserControl2(events[i]);
                        arr[i].Margin = new Thickness(5);
                        this.wrpev.Children.Add(arr[i]);
                
            }
        }

        private void btnNewEventProducer_Click(object sender, RoutedEventArgs e)
        {
          
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new PageIsNew());

            //NavigationService nn = NavigationService.GetNavigationService(this);
            //nn.Navigate(new PageEnterPassword());

        }

        private void txtFind_TextChanged(object sender, TextChangedEventArgs e)
        {

           
        }

        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            events = Global.Service.SelectAllEvent().ToList().Where(x => x.EventName.StartsWith(txtFind.Text)).ToList();
            this.wrpev.Children.Clear();

            Cc();
        }
    }
}
