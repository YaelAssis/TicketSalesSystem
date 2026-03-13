using Model;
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
using ViewModel;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        EventProducer city;
        //List<Castumer> castumers;
        string pageState;
        SiteManager custemer;
        SiteManagerDB db = new SiteManagerDB();
        SiteManagerList lstCustemers;
        SiteManagerList lstCustemers1;
        public Page1()
        {
            InitializeComponent();
            //lstCustemers = db.SelectAll();
            lvcust5.ItemsSource = lstCustemers;

        }
   

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            //EventProducer custemer = new EventProducer();
            //NavigationService n = NavigationService.GetNavigationService(this);
            //n.Navigate(new NewCustemer(custemer, "NEW"));
        }

        private void btnSet_Click(object sender, RoutedEventArgs e)
        {
            //custemer = lvcust5.SelectedItem as EventProducer;
            //NavigationService n = NavigationService.GetNavigationService(this);
            //n.Navigate(new NewCustemer(custemer, "UPDATE"));
        }

        private void btndel_Click(object sender, RoutedEventArgs e)
        {
            //custemer = lvcust5.SelectedItem as EventProducer;

            //new EventProducerDB().Delete(custemer);
            //db = new EventProducerDB();
            //lstCustemers = db.SelectAll();
            //lvcust5.ItemsSource = lstCustemers;
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //lstCustemers = db.SelectAll();
            //lvcust5.ItemsSource = null;
            //lvcust5.ItemsSource = lstCustemers;

        }
    }
}
