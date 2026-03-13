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
    /// Interaction logic for PageSummery.xaml
    /// </summary>
    public partial class PageSummery : Page
    {
        List<Ticket> tt;
        Oorder oo;
        UserControl1[] arr;

        public PageSummery()
        {
            InitializeComponent();
            txtSumToPay.Text = Global.tzover.ToString();
            tt = Global.listT;
            arr = new UserControl1[tt.Count];
            this.wrpev.Children.Clear();
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = new UserControl1(tt[i]);
                arr[i].Margin = new Thickness(5);
                this.wrpev.Children.Add(arr[i]);

            }
            this.oo = Global.oorder;

        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new PageToPay());
            oo.Summry = Global.tzover;
              
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            txtSumToPay.Text = Global.tzover.ToString();
            tt = Global.listT;
            arr = new UserControl1[tt.Count];
            this.wrpev.Children.Clear();
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = new UserControl1(tt[i]);
                arr[i].Margin = new Thickness(5);
                this.wrpev.Children.Add(arr[i]);

            }
            this.oo = Global.oorder;

        }
    }
}

