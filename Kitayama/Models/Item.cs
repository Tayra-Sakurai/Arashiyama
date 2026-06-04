using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kitayama.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DateTime { get; set; } = DateTime.Now;
        public double Income { get; set; } = 0d;
        public double Expense { get; set; } = 0d;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public int PaymentMethodId { get; set; }
        public PaymentMethod PaymentMethod { get; set; } = null!;
    }
}
