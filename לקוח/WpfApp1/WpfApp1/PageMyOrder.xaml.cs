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
using System.Windows.Shapes;
using WpfApp1.ServiceReference1;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for PageMyOrder.xaml
    /// </summary>
    public partial class PageMyOrder : Window
    {
        Oorder oorder;
        string pageStatus;
        public PageMyOrder()
        {
            InitializeComponent();
            Global.oorder=new Oorder();
            this.oorder = Global.oorder;
            this.DataContext = oorder;
           
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            this.DataContext = null;
            this.DataContext = oorder;
            oorder.OrderDate    = DateTime.Today;
            Global.oorder=this.oorder;
           
            this.Close();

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
    }
}
