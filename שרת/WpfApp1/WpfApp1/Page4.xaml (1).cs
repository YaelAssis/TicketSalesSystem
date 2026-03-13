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
    /// Interaction logic for Page4.xaml
    /// </summary>
    public partial class Page4 : Page
    {
        Ticket city;
        //List<Castumer> castumers;
        string pageState;
        Event eve;
        EventDB db = new EventDB();
        EventList lstEvent;
        EventList lstCustemers1;
        public Page4()
        {
            InitializeComponent();
            lstEvent = db.SelectAll();
            lvEvent.ItemsSource = lstEvent;

        }



        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            lstEvent = db.SelectAll();
            lvEvent.ItemsSource = null;
            lvEvent.ItemsSource = lstEvent;

        }

      

        private void btnSet_Click(object sender, RoutedEventArgs e)
        {
            eve = lvEvent.SelectedItem as Event;
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewEvent(eve, "UPDATE"));
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            Event eve = new Event();
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewEvent(eve, "NEW"));
        }

        private void btndel_Click(object sender, RoutedEventArgs e)
        {
            eve = lvEvent.SelectedItem as Event;
            new EventDB().Delete(eve);
            db = new EventDB();
            lstEvent = db.SelectAll();
            lvEvent.ItemsSource = lstEvent;
        }
    }
}

