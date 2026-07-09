#nullable enable
using QBankApi.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.QbankApiServices
{
    public interface IQbankApiService
    {
        Task<List<GeometryInfoResponse>> GetGeometriesAsync(int qbankMediaId);
        MediaResponse? GetQbankMedia(int qbankMediaId);
        string? GetPublicUrl(MediaResponse media);
    }
}
