using CQRS_lib.Data;
using CQRS_lib.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_lib.Repos
{
    public class ItemsRepoImpl : IItemsRepo
    {
        private readonly AppDbContext _db;

        public ItemsRepoImpl(AppDbContext db)
        {
            _db = db;
        }

        public Items GetItem(int id)
        {
            var item = _db.Items.Where(i => i.Id == id).FirstOrDefault();
            return item?? new();
        }

        public List<Items> GetItems()
        {
            var result = _db.Items;
            return result.ToList();
        }

        public int InsertItem(Items item)
        {
            var result = _db.Items.Add(item);
            return _db.SaveChanges();
        }

        public int UpdateItem(Items item)
        {
            try
            {
                _db.Items.Attach(item);
                _db.Entry(item).State = EntityState.Modified;
                return 1;
            }
            catch
            {
                return 0;
            }
        }

        public int DeleteItem(int id)
        {
            var item = _db.Items.Where(i=> i.Id == id).FirstOrDefault();
            if (item != null) { 
                _db.Items.Remove(item);
            }
            return _db.SaveChanges();
        }
    }
}
