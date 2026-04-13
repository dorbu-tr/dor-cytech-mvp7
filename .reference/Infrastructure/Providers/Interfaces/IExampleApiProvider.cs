using System.Threading.Tasks;
using eToro.Infrastructure.Providers.Rest.Interfaces;
using dor-ctyech-mvp7.Infrastructure.Providers.Dto.Requests;
using dor-ctyech-mvp7.Infrastructure.Providers.Dto.Responses;

namespace dor-ctyech-mvp7.Infrastructure.Providers.Interfaces
{
    /// <summary>
    /// Provider interface for Example external API.
    /// TODO: Rename to match your actual external API (e.g., IPaymentApiProvider).
    /// TODO: Add methods for each endpoint you need to call.
    /// </summary>
    public interface IExampleApiProvider : IRestProvider    
    {
        /// <summary>
        /// Example: Get resources from external API.
        /// TODO: Replace with your actual API methods.
        /// </summary>
        Task<GetExampleResourcesResponse> GetResourcesAsync(GetExampleResourcesRequest request);

        /// <summary>
        /// Example: Get resource detail from external API.
        /// TODO: Replace with your actual API methods.
        /// </summary>
        Task<GetExampleResourceDetailResponse> GetResourceDetailAsync(GetExampleResourceDetailRequest request);

        /// <summary>
        /// Example: Create resource in external API.
        /// TODO: Replace with your actual API methods.
        /// </summary>
        Task<CreateExampleResourceResponse> CreateResourceAsync(CreateExampleResourceRequest request);
    }
}
