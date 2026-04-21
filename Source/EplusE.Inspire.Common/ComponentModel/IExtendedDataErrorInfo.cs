using System.ComponentModel;

namespace EplusE.Inspire.Common.ComponentModel
{
    public interface IExtendedDataErrorInfo : IDataErrorInfo
    {
        bool IsValid { get; }
    }
}
