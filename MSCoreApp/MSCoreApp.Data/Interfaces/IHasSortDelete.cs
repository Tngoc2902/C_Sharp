using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebCoreApp.Domain.Interfaces
{
    public interface IHasSortDelete
    {
        bool IsDeleted { get; set; }
    }
}
