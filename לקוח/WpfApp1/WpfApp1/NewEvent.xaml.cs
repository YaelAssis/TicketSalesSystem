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
    /// Interaction logic for NewEvent.xaml
    /// </summary>
    public partial class NewEvent : Page
    {
        //Custemer custemer;
        string status;
        Event custemer;


        public NewEvent(Event custemer, string status)
        {
            InitializeComponent();
            this.custemer = custemer;
            this.status = status;
            //cmbCity.ItemsSource = new EventProducerDB().SelectAll();
            this.DataContext = this.custemer;
        }



        private void btnok_Click_1(object sender, RoutedEventArgs e)
        {
            {
                this.DataContext = null;
                this.DataContext = custemer;

                custemer.ProducerCode = new EventProducerDB().SelectById(1);

                if (status == "NEW")
                {
                    //new PeopleDB().Insert(custemer.People);
                    //int a = custemer.People.Id;
                    //MessageBox.Show(  " " + a);
                    new EventDB().Insert(custemer);

                }
                if (status == "UPDATE")
                {
                    new EventDB().Update(custemer);

                }
                NavigationService n = NavigationService.GetNavigationService(this);
                n.GoBack();

            }
        }
    }
}
