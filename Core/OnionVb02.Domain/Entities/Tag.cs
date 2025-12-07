using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionVb02.Domain.Entities
{
    public class Tag : BaseEntity
    {
        public string TagName { get; set; }

        public virtual ICollection<Book> Books { get; set; }
    }
}
