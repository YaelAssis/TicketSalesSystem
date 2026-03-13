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
    /// Interaction logic for Page2.xaml
    /// </summary>
    public partial class Page2 : Page
    {
        Oorder city;
        //List<Castumer> castumers;
        string pageState;
        Oorder oorder;
        OorderDB db = new OorderDB();
        OrderList lstoorders;
        OrderList lstoorders1;
        public Page2()
        {
            InitializeComponent();
            lstoorders = db.SelectAll();
            lvorder.ItemsSource = lstoorders;

        }


     
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            lstoorders = db.SelectAll();
            lvorder.ItemsSource = null;
            lvorder.ItemsSource = lstoorders;

        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            Oorder oorder = new Oorder();
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewCustemer(oorder, "NEW"));
        }

        private void btnSet_Click(object sender, RoutedEventArgs e)
        {
            oorder = lvorder.SelectedItem as Oorder;
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewCustemer(oorder, "UPDATE"));
        }

        private void btndel_Click(object sender, RoutedEventArgs e)
        {
            oorder = lvorder.SelectedItem as Oorder;

            new OorderDB().Delete(oorder);
            db = new OorderDB();
            lstoorders = db.SelectAll();
            lvorder.ItemsSource = lstoorders;
        }
    }
}
