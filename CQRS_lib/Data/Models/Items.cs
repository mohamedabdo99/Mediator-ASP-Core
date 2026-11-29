using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_lib.Data.Models
{
    public class Items
    {
        [Key]
        public int Id { get; set; }

        public double Price { get; set; }

        public string Notes { get; set; }
    }
}
