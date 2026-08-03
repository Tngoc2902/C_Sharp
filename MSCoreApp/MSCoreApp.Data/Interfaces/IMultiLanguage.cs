using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebCoreApp.Domain.Interfaces
{
    public interface IMultiLanguage<T>
    {
        T LanguageId { get;set; }
    }
}
