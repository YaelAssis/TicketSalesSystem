using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Interaction logic for NewEventProducer.xaml
    /// </summary>
    public partial class NewEventProducer : Window
    {
        string pageStatus;
        EventProducer eventProducer;
        People p;
        public NewEventProducer(EventProducer eve,string status)
        {
            InitializeComponent();
            this.eventProducer = eve;
            if (status == "NEW" ) 
            {
                this.stkPeople.DataContext = p;
                p =new People();

            }
            this.stkPeople.DataContext = p ;
            this.stkEP.DataContext = eventProducer;
            this.pageStatus = status;
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            
            

            if (pageStatus == "NEW")
                
            {
                p.FirstName=txtFirstName.Text;
                p.LastName=txtLastName.Text;
                p.Email = txtEmail.Text;
                p.PhoneNumber=txtPhonNumber.Text;
                Global.Service.InsertPeople (p);
                p=  Global.Service.SelectLast();
                this.eventProducer.People =p;
                eventProducer.ComanyName=txtCompanyName.Text;
                if (rdcompany.IsChecked == true)
                {
                   
                    eventProducer.Type = rdcompany.IsChecked.ToString();
                    


                }
                else
                {
                    eventProducer.Type = rdprati.IsChecked.ToString();
                }

                EventProducer EV= Global.Service.InsertEventProducer(eventProducer);
                Global.eventProducer = EV;
                Global.eventProducer=Global.Service.SelectAllEventProducer().Last();
                //MessageBox.Show(Global.eventProducer.Id.ToString());
                
               
                if (Allgood1()==false)
                {
                   MessageBox.Show("ישנו שדה ריק");
                }
                if (Allgood2() == false)
                {
                    MessageBox.Show("@ הטקסט חייב לכלול את התו ");

                }
                if (Allgood3() == false)
                {
                    MessageBox.Show("טלפון הינו שדה חובה ");

                }
                //if (Allgood4() == false)
                //{

                //    MessageBox.Show("יש ללחוץ על אחד מין האפשריות ");

                //}

                if (Allgood4() == false)
                {
                    MessageBox.Show("מספר הטלפון קיים במערכת");
                }
                else
                {
                 this.Close();
                }
                


            }

            //if (pageStatus=="UPDATE")
            //{
            //   Global.Service.UpdateEventProducer(eventProducer);
            //}




        }
        public bool Allgood1()
        {
            if (txtFirstName.Text.Length == 0||txtLastName.Text.Length==0  )
            {
                return false;
            }
            
            return true;


        }
        public bool Allgood2()
        {
            if (ErrorTextBlock.Visibility == Visibility.Visible|| txtEmail.Text.Length == 0)
            {
              return false;  
            }

            return true;

        }
        public bool Allgood3()
        {
            if ( txtPhonNumber.Text.Length == 0)   
            {
                return false;
            }

            return true;

        }
        public bool Allgood4()
        {
            List<EventProducer> eventProducers = Global.Service.SelectAllEventProducer().ToList();
            eventProducers = eventProducers.Where(x => x.People.PhoneNumber == txtPhonNumber.Text).ToList();
            if (eventProducers.Count == 0)
            {
                return false;
            }
            return true;
        }
        private void btnev_Click(object sender, RoutedEventArgs e)
        {
            //this.Close();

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

        private void rdcompany_Checked(object sender, RoutedEventArgs e)
        {
            if (rdcompany.IsChecked==true)
            {
                txtCompanyName.Visibility = Visibility.Visible;
                txt.Visibility = Visibility.Visible;
            }
            //else
            //{
            //    txtCompanyName.Visibility = Visibility.Hidden;
            //    txt.Visibility = Visibility.Hidden;
            //}
        }

        private void rdprati_Checked(object sender, RoutedEventArgs e)
        {
            if (rdprati.IsChecked==true)
            {
                txtCompanyName.Visibility = Visibility.Hidden;
                txt.Visibility = Visibility.Hidden;
            }
        }

        private void txtPhonNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsPhoneNumberValid(txtPhonNumber.Text) == false)
            {

                ErrorText.Visibility = Visibility.Visible;

            }
            else
            {
                ErrorText.Visibility = Visibility.Collapsed;
            }
            



        }
        public bool IsPhoneNumberValid(string phoneNumber)
        {
            string pattern = @"^\(?\d{3}\)?-? *\d{3}-? *-?\d{4}$";
            Regex regex = new Regex(pattern);
            return regex.IsMatch(phoneNumber);
        }

        private void txtFirstName_TextChanged(object sender, TextChangedEventArgs e)
        {
          
        }

        private void txtLastName_TextChanged(object sender, TextChangedEventArgs e)
        {
           
        }
    }
}
