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
    /// Interaction logic for Page3.xaml
    /// </summary>
    public partial class Page3 : Page
    {
        Ticket city;
        //List<Castumer> castumers;
        string pageState;
        Ticket custemer;
        TicketDB db = new TicketDB();
        TicketList lstCustemers;
        TicketList lstCustemers1;
        public Page3()
        {
            InitializeComponent();
            lstCustemers = db.SelectAll();
            lvcust7.ItemsSource = lstCustemers;

        }



        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            lstCustemers = db.SelectAll();
            lvcust7.ItemsSource = null;
            lvcust7.ItemsSource = lstCustemers;

        }

        private void btnSet_Click_1(object sender, RoutedEventArgs e)
        {
            custemer = lvcust7.SelectedItem as Ticket;
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewTicket(custemer, "UPDATE"));
        }

        private void btnNew_Click_1(object sender, RoutedEventArgs e)
        {
            Ticket custemer = new Ticket();
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewTicket(custemer, "NEW"));
        }

        private void btndel_Click_1(object sender, RoutedEventArgs e)
        {
            new TicketDB().Delete(custemer);
            db = new TicketDB();
            lstCustemers = db.SelectAll();
            lvcust7.ItemsSource = lstCustemers;
        }
    }
}
