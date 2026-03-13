using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
namespace ViewModel
{
    public class OorderDB : BaseDB
    {
        public override BaseEntity CreateModel(BaseEntity entity)
        {
            Oorder p = entity as Oorder;
            p.Id = (int)reader["Id"];
            p.OrderDate = Convert.ToDateTime(reader["OrderDate"]);
            p.Summry = Convert.ToInt32(reader["Summry"]);
            p.Creditnumber = reader["Creditnumber"].ToString();
            p.Validity = Convert.ToDateTime(reader["Validity"]);
            p.Digits = reader["Digits"].ToString();
            p.Email = reader["Email"].ToString();
            p.CustomerName = reader["CustomerName"].ToString();
           
            return p;
        }

        public override BaseEntity NewEntity()
        {
            return new Oorder() as BaseEntity;

        }
        public void Insert(Oorder oorder)
        {
            string ss = string.Format("INSERT INTO Oorder (OrderDate, Summry, Creditnumber,Validity,Digits,Email,CustomerName) " + " values(N'{0}',{1},N'{2}',N'{3}',N'{4}',N'{5}',N'{6}')", oorder.OrderDate.ToString("yyyy-MM-dd"), oorder.Summry, oorder.Creditnumber, oorder.Validity.ToShortDateString(), oorder.Digits, oorder.Email, oorder.CustomerName);
            base.SaveChanges(ss);
            oorder.Id = LastId;


        }
        public void Update(Oorder oorder)
        {
            string sss = "UPDATE Oorder SET Oorder.OrderDate='" + oorder.OrderDate.ToShortDateString() + "',Oorder.Summry=" + oorder.Summry + ",Oorder.Creditnumber='" + oorder.Creditnumber + "',Oorder .Validity='"+ oorder.Validity.ToString("yyyy-MM-dd") + "',Oorder .Digits='" + oorder.Digits + "',Oorder .Email=N'" + oorder.Email + "',Oorder .CustomerName=N'" + oorder.CustomerName+ "' WHERE (Oorder.ID =" + oorder.Id + ")";
            base.SaveChanges(sss);
        }
        public void Delete(Oorder oorder)
        {
            string s = "DELETE  FROM Oorder WHERE (Oorder.ID=" + oorder.Id + ")";
            base.SaveChanges(s);
        }
        public Oorder SelectById(int id)
        {
            command.CommandText = "select * FROM Oorder WHERE Id=" + id + "";
            OrderList order = new OrderList(base.Select());
            return order[0];

        }
        public OrderList SelectAll()
        {
            command.CommandText = "SELECT * FROM Oorder";
            OrderList eve = new OrderList(base.Select());
            return eve;
        }
    }
}
