using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kitayama.Models
{
    public class SmallCategory : Category
    {
        public int LargeCategoryId { get; set; }

        public LargeCategory LargeCategory { get; set; } = null!;
    }
}
