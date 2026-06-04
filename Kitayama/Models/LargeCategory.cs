using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kitayama.Models
{
    public class LargeCategory : Category
    {
        public ICollection<SmallCategory> SmallCategories { get; } = new HashSet<SmallCategory>();
    }
}
