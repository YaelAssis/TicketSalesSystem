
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
using Model;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for NewCustemer.xaml
    /// </summary>
    public partial class NewCustemer : Page
    {
        //Custemer custemer;
        string status;
        Oorder ooorder;
        public NewCustemer(Oorder custemer, string status)
        {
            InitializeComponent();
            this.ooorder = custemer;
            this.status = status;
            //cmbCity.ItemsSource = new EventProducerDB().SelectAll();
           this.DataContext= this.ooorder;
        }

        private void btnok_Click(object sender, RoutedEventArgs e)
        {
            this.DataContext = null;
            this.DataContext = ooorder;
          

            
            if (status == "NEW")
            {
                
                new OorderDB().Insert(ooorder);

            }
            if (status == "UPDATE")
            {
                new OorderDB().Update(ooorder);

            }
            NavigationService n = NavigationService.GetNavigationService(this);
            n.GoBack();

        }
    }
}
