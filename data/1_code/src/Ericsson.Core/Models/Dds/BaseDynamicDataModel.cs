using EPiServer.Data;
using EPiServer.Data.Dynamic;

namespace Ericsson.Core.Models.Dds
{
    /// <inheritdoc />
    /// <summary>
    /// Base class for all types stored in EPiServer Dynamic Data Store
    /// </summary>
    /// <seealso cref="T:EPiServer.Data.Dynamic.IDynamicData" />
    public abstract class BaseDynamicDataModel: IDynamicData
    {
        public Identity Id { get; set; }
    }
}
