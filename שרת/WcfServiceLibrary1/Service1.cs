using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using ViewModel;
using System.Drawing;

namespace WcfServiceLibrary1
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
    public class Service1 : IService1
    {

        public void DeleteEvent(Event Eevent)
        {
             new EventDB().Delete(Eevent);
        }

        public void DeleteEventProducer(EventProducer eventProducer)
        {
            new EventProducerDB().Delete(eventProducer);
        }

        public void DeleteOorder(Oorder Ooorder)
        {
            new OorderDB().Delete(Ooorder);
        }

        public void DeletePeople(People people)
        {
            new PeopleDB().Delete(people);
        }

        public void DeleteSiteManager(SiteManager siteManager)
        {
            new SiteManagerDB().Delete(siteManager);
        }

        public void DeleteTicket(Ticket ticket)
        {
            new TicketDB().Delete(ticket);
        }

        public Byte[] GetImage(string fileName)
        {
            string path = BaseDB.GetCurrectPath() + @"\Pic\" + fileName;
            if (File.Exists(path))
            {
                return File.ReadAllBytes(path);
            }
            return null;

        }

        public string GetCurrectPath()
        {

            return BaseDB.GetCurrectPath();
        }


        

        public void InsertEvent(Event Eevent)
        {
            new EventDB().Insert(Eevent);
        }

        public EventProducer InsertEventProducer(EventProducer eventProducer)
        {
         return   new EventProducerDB().Insert(eventProducer);
        }

        public void InsertOorder(Oorder Ooorder)
        {
            new OorderDB().Insert(Ooorder);
        }

        public void InsertPeople(People people)
        {
            new PeopleDB().Insert(people);
        }

        public void InsertSiteManager(SiteManager siteManager)
        {
            new SiteManagerDB().Insert(siteManager);
        }

        public void InsertTicket(Ticket ticket)
        {
            new TicketDB().Insert(ticket);
        }

        public EventList SelectAllEvent()
        {
           return new EventDB().SelectAll();
        }
        public TicketList SelectAllEvents(int id)
        {
            return  new TicketDB().SelectAllEvents(id);
        }

        public EventProducerList SelectAllEventProducer()
        {
            return new EventProducerDB().SelectAll();
        }

        public OrderList SelectAllOorder()
        {
            return new OorderDB().SelectAll();
        }

        public SiteManagerList SelectAllSiteManager()
        {
            return new SiteManagerDB().SelectAll();
        }

        public TicketList SelectAllTicket()
        {
            return new TicketDB().SelectAll();
        }
        public People SelectLast()
        {
            return new PeopleDB().SelectLast();
        }

        public void UpdateEvent(Event Eevent)
        {
            new EventDB().Update(Eevent);
        }

        public void UpdateEventProducer(EventProducer eventProducer)
        {
            new EventProducerDB().Update(eventProducer);
        }

        public void UpdateOorder(Oorder Ooorder)
        {
            new OorderDB().Update(Ooorder);
        }

        public void UpdatePeople(People people)
        {
            new PeopleDB().Update(people);
        }

        public void UpdateSiteManager(SiteManager siteManager)
        {
            new SiteManagerDB().Update(siteManager);
        }

        public void UpdateTicket(Ticket ticket)
        {
            new TicketDB().Update(ticket);
        }


        public void SaveImage(Byte[] imageArray, string filename)
        {
            var stream = new MemoryStream(imageArray);
            System.Drawing.Image img = System.Drawing.Image.FromStream(stream);
            string path = BaseDB.GetCurrectPath() + @"\Pic\" + filename;
            img.Save(path);
        }

        public TicketList SelectAllRows(int id, int row)
        {
            return new TicketDB().SelectAllRows(id,row);

        }

        public TicketList SelectAllMySales(int id, int orderCode)
        {
            return new TicketDB().SelectAllMySales(id, orderCode);

        }
    }
}
