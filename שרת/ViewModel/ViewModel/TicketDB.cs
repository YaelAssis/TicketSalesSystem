using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class TicketDB : BaseDB
    {
     
        public override BaseEntity CreateModel(BaseEntity entity)
        {
            Ticket p = entity as Ticket;
            p.Id = (int)reader["Id"];
            p.SeatNumber = Convert.ToInt32(reader["SeatNumber"]);
            p.ColNum = Convert.ToInt32(reader["ColNum"]);
            p.RowNum = Convert.ToInt32(reader["RowNum"]);
            int a = Convert.ToInt32(reader["EventCode"]);
            p.EventCode = new EventDB().SelectById(a);
            int b = Convert.ToInt32(reader["OrderCode"]);
            p.OrderCode = new OorderDB().SelectById(b);
            return p;
        }

        public override BaseEntity NewEntity()
        {
            return new Ticket() as BaseEntity;
        }

        public void Insert(Ticket ticket)
        {
            string ss = string.Format("INSERT INTO Ticket (SeatNumber, ColNum, RowNum,OrderCode,EventCode) " + " values({0},{1},{2},{3},{4})", ticket.SeatNumber, ticket.ColNum, ticket.RowNum, ticket.OrderCode.Id, ticket.EventCode.Id);
            base.SaveChanges(ss);

        }
        public void Update(Ticket ticket)
        {
            string sss = "UPDATE Ticket SET Ticket.OrderCode=" + ticket.OrderCode.Id + " WHERE Ticket.ID = " + ticket.Id + " ";
            base.SaveChanges(sss);
        }
        public void Delete(Ticket ticket)
        {
            string s = "DELETE  FROM Ticket WHERE (Ticket.ID=" + ticket.Id + ")";
            base.SaveChanges(s);
        }
        public TicketList SelectAll()
        {
            command.CommandText = "SELECT * FROM Ticket";
            TicketList e = new TicketList(base.Select());
            return e;
        }
        public TicketList SelectAllEvents(int id)
        {

            command.CommandText = " SELECT * FROM Ticket  WHERE EventCode=" + id + " ";
            TicketList e = new TicketList(base.Select());
            return e;
        }
        public TicketList SelectAllRows(int id,int row)
        {
            command.CommandText = "SELECT * FROM Ticket WHERE EventCode = " + id+ " AND RowNum = "+ row+"";
            TicketList e = new TicketList(base.Select());
            return e;
        }
        public TicketList SelectAllMySales(int id, int orderCode)
        {
            command.CommandText = "SELECT * FROM Ticket WHERE EventCode = " + id + "  AND OrderCode != 1" + orderCode;
            TicketList e = new TicketList(base.Select());
            return e;
        }
    }
}
