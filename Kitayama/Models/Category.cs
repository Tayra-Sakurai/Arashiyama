using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kitayama.Models
{
    /// <summary>
    /// The base class for categories.
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Gets or sets the category's identifier.
        /// </summary>
        /// <value>
        /// The category identifier.
        /// </value>
        public int CategoryId { get; set; }

        /// <summary>
        /// Category name.
        /// </summary>
        /// <value>
        /// The category name.
        /// </value>
        public string Name { get; set; }
    }
}
