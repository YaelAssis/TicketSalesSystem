using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class EventProducerDB:BaseDB
    {
        public override BaseEntity CreateModel(BaseEntity entity)
        {
            EventProducer p = entity as EventProducer;
            p.Id = Convert.ToInt32(reader["Id"]);
            p.Type = reader["Type"].ToString();
            p.ComanyName = reader["ComanyName"].ToString();
            int aa  = Convert.ToInt32(reader["People"]);
            p.People =  new PeopleDB().SelectById(aa);
           
            return p;
        }                                                              
                               
        public override BaseEntity NewEntity()
        {

            return new EventProducer() as BaseEntity;
        }
        public EventProducer Insert(EventProducer EeventProducer)
        {
           
            string ss = string.Format("INSERT INTO EventProducer (Type, ComanyName, People) " + " values(N'{0}',N'{1}',{2})", EeventProducer.Type, EeventProducer.ComanyName, EeventProducer.People.Id);
            base.SaveChanges(ss);
            EeventProducer.Id = LastId;
            return EeventProducer;


        }
        public void Update(EventProducer EeventProducer)
        {
            new PeopleDB().Update(EeventProducer.People);
            string sss = "UPDATE EventProducer SET EventProducer.Type=N'" + EeventProducer.Type + "',EventProducer.ComanyName=N'" + EeventProducer.ComanyName + "'   WHERE Id=" + EeventProducer.Id ;
            base.SaveChanges(sss);
        }
        public void Delete(EventProducer EeventProducer)
        {
            string s = "DELETE  FROM EventProducer WHERE (EventProducer.ID=" + EeventProducer.Id + ")";
            base.SaveChanges(s);
        }

        public EventProducer SelectById(int id)
        {
            command.CommandText = "select * FROM EventProducer WHERE Id=" + id + "";
            EventProducerList eventProducer = new EventProducerList(base.Select());
            return eventProducer[0];

        }
        public EventProducerList SelectAll()
        {
            command.CommandText = "SELECT * FROM EventProducer";
            EventProducerList eve = new EventProducerList(base.Select());
            return eve;
        }
    }
}
