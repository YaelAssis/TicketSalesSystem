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
    /// Interaction logic for NewEventpro.xaml
    /// </summary>
    public partial class NewEventpro : Page
    {
        //Custemer custemer;
        string status;
        EventProducer custemer;
        public NewEventpro(EventProducer custemer, string status)
        {
            InitializeComponent();
            this.custemer = custemer;
            this.status = status;
            //cmbCity.ItemsSource = new EventProducerDB().SelectAll();
            this.DataContext = this.custemer.People;
        }



        private void btnok_Click_1(object sender, RoutedEventArgs e)
        {
            {
                this.DataContext = null;
                this.DataContext = custemer;
             

              //  custemer.People = new PeopleDB().SelectById(1);
                if (status == "NEW")
                   
                {
                    
                    new PeopleDB().Insert(custemer.People);
                    int a = custemer.People.Id;
                    MessageBox.Show(" " + a);
                    custemer.Type = "sdd";
                    custemer.ComanyName = "fdfd";
                    
                    new EventProducerDB().Insert(custemer);

                }
                if (status == "UPDATE")
                {
                    new EventProducerDB().Update(custemer);

                }
                NavigationService n = NavigationService.GetNavigationService(this);
                n.GoBack();

            }
        }
    }
}
