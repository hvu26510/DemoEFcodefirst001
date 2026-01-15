using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEFcodefirst.Model
{
    internal class Category
    {
        [Key]
        public int ID { get; set; }
        public string CategoryName { get; set; }

        public ICollection<Product>? products { get; set; }
    }
}
