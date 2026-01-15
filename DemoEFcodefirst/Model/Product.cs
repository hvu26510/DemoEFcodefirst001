using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEFcodefirst.Model
{
    internal class Product
    {
        [Key]
        public int ID {  get; set; }
        public string Name { get; set; }
        public int Price { get; set; }

        public int CategoryID { get; set; }

        [ForeignKey(nameof(CategoryID))]
        public Category? category { get; set; }
    }
}
