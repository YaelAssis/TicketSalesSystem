using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
namespace ViewModel
{
    public class OrderDB : BaseDB
    {
        public override BaseEntity CreateModel(BaseEntity entity)
        {
            Order p = entity as Order;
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
            return new Order() as BaseEntity;

        }
        public void Insert(Order Order)
        {
            string ss = string.Format("INSERT INTO Order (OrderDate, Summry, Creditnumber,Validity,Digits,Email,CustomerName) " + " values(N'{0}',{1},N'{2}',N'{3}',N'{4}',N'{5}',N'{6}')", Order.OrderDate, Order.Summry, Order.Creditnumber, Order.Validity, Order.Digits, Order.Email, Order.CustomerName);
            base.SaveChanges(ss);

        }
        public void Update(Order Order)
        {
            string sss = "UPDATE Order SET Order.OrderDate='" + Order.OrderDate + "',Order.Summry='" + Order.Summry + "',Order.Creditnumber='" + Order.Creditnumber + "',Order .Validity='"+ Order.Validity + "',Order .Digits='" + Order.Digits + "',Order .Email='" + Order.Email + "',Order .CustomerName='" + Order.CustomerName;
            base.SaveChanges(sss);
        }
        public void Delete(Order Order)
        {
            string s = "DELETE  FROM Order WHERE (Order.ID=" + Order.Id + ")";
            base.SaveChanges(s);
        }
        public Order SelectById(int id)
        {
            command.CommandText = "select * FROM Order WHERE Id=" + id + "";
            OrderList order = new OrderList(base.Select());
            return order[0];

        }
    }
}
