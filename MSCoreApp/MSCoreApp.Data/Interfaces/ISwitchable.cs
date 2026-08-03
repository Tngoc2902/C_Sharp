using MSCoreApp.Data.Enums;

namespace WebCoreApp.Domain.Interfaces
{
    public interface ISwitchable
    {
        Status Status { get; set; }
    }
}
