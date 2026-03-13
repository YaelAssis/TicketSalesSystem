using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class SiteManagerDB : PeopleDB
    {
        public override BaseEntity CreateModel(BaseEntity entity)
        {
            SiteManager e = entity as SiteManager;
            base.CreateModel(e);
            e.IsManager = (bool)reader["IsManager"];
            return e;
        }

        public override BaseEntity NewEntity()
        {
            return new SiteManager() as BaseEntity;
        }
     
        public void Insert(SiteManager s)
        {
            base.Insert(s as People);
            s.Id = LastId;
            string s1 = string.Format("INSERT INTO SiteManager(Id,IsManager) VALUSE ({0},N'{1}') ", s.Id, s.IsManager);
            base.SaveChanges(s1);
        }
        public void Update(SiteManager ss)
        {
            base.Update(ss as People);
            string s2 = "UPDATE SiteManager SET SiteManager.IsManager=" + ss.IsManager + "WHERE(SiteManager.ID=" + ss.Id + ")";
            base.SaveChanges(s2);
        }
        public void Delete(SiteManager sss)
        {
            string s3 = "DELETE * FROM SiteManager WHERE (SiteManager.Id=" + sss.Id + ") ";
            SaveChanges(s3);
            base.Delete(sss);
        }
        public SiteManagerList SelectAll()
        {
            command.CommandText = "SELECT People.* , SiteManager.IsManager FROM SiteManager INNER JOIN People ON SiteManager.Id = People.Id   ";
            SiteManagerList eve = new SiteManagerList(base.Select());
            return eve;
        }
    }
}
