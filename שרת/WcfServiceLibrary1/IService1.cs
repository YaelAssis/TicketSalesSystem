using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using ViewModel;
using Model;
using System.Drawing;

namespace WcfServiceLibrary1
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
         People SelectLast();
        [OperationContract]
        Byte[] GetImage(string fileName);
        [OperationContract]
        string GetCurrectPath();
        [OperationContract]
        EventList SelectAllEvent();
        [OperationContract]
        void InsertEvent(Event Eevent);
        [OperationContract]
        void UpdateEvent(Event Eevent);
        [OperationContract]
        void DeleteEvent(Event Eevent);
        [OperationContract]

        EventProducerList SelectAllEventProducer();
        [OperationContract]
        TicketList SelectAllRows(int id, int row);

        [OperationContract]
        EventProducer InsertEventProducer(EventProducer eventProducer);
        [OperationContract]
        void UpdateEventProducer(EventProducer eventProducer);
        [OperationContract]
        void DeleteEventProducer(EventProducer eventProducer);
        [OperationContract]
        OrderList SelectAllOorder();
        [OperationContract]
        void InsertOorder(Oorder Ooorder);
        [OperationContract]
        void UpdateOorder(Oorder Ooorder);
        [OperationContract]
        void DeleteOorder(Oorder Ooorder);
        [OperationContract]
        
        void InsertPeople(People people);
        [OperationContract]
        void UpdatePeople(People people);
        [OperationContract]
        void DeletePeople(People people);
        [OperationContract]
        SiteManagerList SelectAllSiteManager();
        [OperationContract]
        void InsertSiteManager(SiteManager siteManager);
        [OperationContract]
        void UpdateSiteManager(SiteManager siteManager);
        [OperationContract]
        void DeleteSiteManager(SiteManager siteManager);
        [OperationContract]
        TicketList SelectAllTicket();
        [OperationContract]
        TicketList SelectAllEvents(int id);
        [OperationContract]
        TicketList SelectAllMySales(int id, int orderCode);

        [OperationContract]
        void InsertTicket(Ticket ticket);
        [OperationContract]
        void UpdateTicket(Ticket ticket);
        [OperationContract]
         void SaveImage(Byte[] imageArray, string filename);

        [OperationContract]
        void DeleteTicket(Ticket ticket);
    
    } 

    // Use a data contract as illustrated in the sample below to add composite types to service operations.
    // You can add XSD files into the project. After building the project, you can directly use the data types defined there, with the namespace "WcfServiceLibrary1.ContractType".
    [DataContract]
    public class CompositeType
    {
        bool boolValue = true;
        string stringValue = "Hello ";

        [DataMember]
        public bool BoolValue
        {
            get { return boolValue; }
            set { boolValue = value; }
        }

        [DataMember]
        public string StringValue
        {
            get { return stringValue; }
            set { stringValue = value; }
        }
    }
}
