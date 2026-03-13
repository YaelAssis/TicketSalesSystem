using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class EventDB : BaseDB
    {
        public override BaseEntity CreateModel(BaseEntity entity)
        {
            Event ev = entity as Event;
            ev.Id = (int)reader["Id"];
            int a = Convert.ToInt32(reader["ProducerCode"]);
            ev.ProducerCode = new EventProducerDB().SelectById(a);
            ev.EventName = reader["EventName"].ToString();
            ev.EventDate = Convert.ToDateTime(reader["EventDate"]);
            ev.EventTime = (int)reader["EventTime"];
            ev.DayOrNight = reader["DayOrNight"].ToString();
            ev.TicketPrice = Convert.ToDouble(reader["TicketPrice"]);
            ev.Comments = reader["Comments"].ToString();
            ev.TypeEvent = reader["TypeEvent"].ToString();
            ev.EventDurtion = Convert.ToInt32(reader["EventDurtion"]);
            ev.Pic = reader["Pic"].ToString();
            return ev;
           
        }

        public override BaseEntity NewEntity()
        {
            return new Event() as BaseEntity;
        }

        public Event SelectById(int id)
        {
            command.CommandText = "select *FROM Event WHERE Id=" + id + "";
            EventList ProducerCode = new EventList(base.Select());
            return ProducerCode[0];

        }
      
        public void Insert(Event Eevent)
        {
            string ss = string.Format("INSERT INTO Event (ProducerCode, EventName, EventDate,EventTime,DayOrNight,TicketPrice,Comments,TypeEvent,EventDurtion,Pic) " + " values({0},N'{1}',N'{2}',{3},N'{4}',{5},N'{6}',N'{7}',{8},N'{9}')", Eevent.ProducerCode.Id, Eevent.EventName, Eevent.EventDate.ToString("yyyy-MM-dd"), Eevent.EventTime, Eevent.DayOrNight, Eevent.TicketPrice, Eevent.Comments, Eevent.TypeEvent, Eevent.EventDurtion, Eevent.Pic );
             base.SaveChanges(ss);
            Eevent.Id = LastId;


        }
        public void Update(Event Eevent)
        {
            string sss = "UPDATE Event SET Event.ProducerCode=" + Eevent.ProducerCode.Id + " ,EventName=N'" + Eevent.EventName + "' ,Event.EventDate='" + Eevent.EventDate.ToShortDateString() + "',Event.EventTime=" + Eevent.EventTime + ",Event.DayOrNight=N'" + Eevent.DayOrNight + "',Event.TicketPrice=" + Eevent.TicketPrice + ",Event.Comments=N'" + Eevent.Comments + "',Event.TypeEvent=N'" + Eevent.TypeEvent + "',Event.EventDurtion=" + Eevent.EventDurtion + ",Event.Pic=N'" + Eevent.Pic + "' WHERE (Event.ID =" + Eevent.Id + ")";
            base.SaveChanges(sss);
        }
        public void Delete(Event Eevent)
        {

            string s = "DELETE  FROM Event WHERE (Event.ID=" + Eevent.Id + ")";
            base.SaveChanges(s);
        }

        public EventList SelectAll()
        {
            command.CommandText = "SELECT * FROM Event";
            EventList eve = new EventList(base.Select());
            return eve;
        }
    }

}
