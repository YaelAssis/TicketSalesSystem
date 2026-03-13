using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class PeopleDB : BaseDB
    {
        public override BaseEntity CreateModel(BaseEntity entity)
        {
            People p = entity as People;
            p.Id = (int)reader["Id"];
            p.FirstName = reader["FirstName"].ToString();
            p.LastName = reader["LastName"].ToString();
            p.PhoneNumber = reader["PhoneNumber"].ToString();
            p.Email = reader["Email"].ToString();
          
            return p;
        }
        
        public override BaseEntity NewEntity()
        {
            return new People() as BaseEntity;
        }
        public void Insert(People people)
        {
            string ss = string.Format("INSERT INTO People (FirstName, LastName, PhoneNumber,Email) " + " values(N'{0}',N'{1}','{2}',N'{3}')", people.FirstName, people.LastName, people.PhoneNumber, people.Email);
            base.SaveChanges(ss);
            people.Id = LastId;

        }
        public void Update(People people)
        {
            string sss = "UPDATE People SET People.FirstName=N'" + people.FirstName + "',people.LastName=N'" + people.LastName + "',People.PhoneNumber='" + people.PhoneNumber + "',People.Email=N'" + people.Email + "' WHERE (People.ID =" + people.Id + ")";
            base.SaveChanges(sss);
        }
        public void Delete(People people)
        {
            string s = "DELETE  FROM People WHERE (people.ID=" + people.Id + ")";
            base.SaveChanges(s);
        }
        public People SelectById(int id)
        {
            command.CommandText = "select *  FROM People  WHERE Id=" + id + "";
            
            return (People) base.Select()[0]; 

        }
         public People SelectLast()
        {
           
            command.CommandText = "select *  FROM People ";
            PeopleList peoples =new PeopleList ( base.Select());
            return peoples[peoples.Count-1]; 

        }

    }
}
