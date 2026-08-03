using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebCoreApp.Domain.Interfaces
{
    public interface IHasSeoMetaData
    {
        string SeoPageTitle { get; set; }
        string SeoPageDescription { get; set; }
        string SeoKeywords { get; set; }

        string SeoAlias { get; set; }
    }
}
