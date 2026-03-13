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
    /// Interaction logic for pagecastomer.xaml
    /// </summary>
    public partial class pagecastomer : Page
    {
        EventProducer city;


        //List<Castumer> castumers;
        string pageState;
        EventProducer eventProducer;
        EventProducerDB db = new EventProducerDB();
        EventProducerList lstEventProducer;
        EventProducerList lstCustemers1;

        public pagecastomer()
        {
            InitializeComponent();
            lstEventProducer = db.SelectAll();
            lvEventProducer.ItemsSource = lstEventProducer;

            Miluycmb();


        }
        public void Miluycmb()
        {

            cumcities.ItemsSource = new EventProducerDB().SelectAll();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            lvEventProducer.ItemsSource = lstEventProducer.Where(u => u.Id == Convert.ToInt32(txtid.Text));
        }

        private void txtname_TextChanged(object sender, TextChangedEventArgs e)
        {
            //lvcust.ItemsSource = lstCustemers.Where(x => x.Firstname.StartsWith (txtname.Text)).ToList();

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            //lvcust.ItemsSource = lstCustemers.Where(x => x.ClubPoint >= Convert.ToInt32(txtclub1.Text) && x.ClubPoint <= Convert.ToInt32(txtclub2.Text));
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

            //lvcust.ItemsSource = lstCustemers.Where(c => c.BirthDay.Year >= Convert.ToInt32(txtdate.Text) );
        }

        private void cumcities_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //City c= (City)cumcities.SelectedItem as City;
            //lvcust.ItemsSource= lstCustemers.Where(cu => cu.city .Id ==c.Id);

        }

        private void txtclub1_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtclub2_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtdate_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            EventProducer custemer = new EventProducer();
            custemer.People=new People();
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewEventpro(custemer, "NEW"));
        }

        private void btnSet_Click(object sender, RoutedEventArgs e)
        {
            eventProducer = lvEventProducer.SelectedItem as EventProducer;
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewEventpro(eventProducer, "UPDATE"));
        }

        private void btndel_Click(object sender, RoutedEventArgs e)
        {
            eventProducer = lvEventProducer.SelectedItem as EventProducer;

            new EventProducerDB().Delete(eventProducer);
            db = new EventProducerDB();
            lstEventProducer = db.SelectAll();
            lvEventProducer.ItemsSource = lstEventProducer;
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            lstEventProducer = db.SelectAll();
            lvEventProducer.ItemsSource = null;
            lvEventProducer.ItemsSource = lstEventProducer;

        }
    }
}
