using Shouldly;
using dor-ctyech-mvp7.Tests.System.Infrastructure.Providers.Dto.Requests;
using dor-ctyech-mvp7.Tests.System.Tests.Abstract;

namespace dor-ctyech-mvp7.Tests.System.Tests.Concrete
{
    /// <summary>
    /// EXAMPLE: System tests for example endpoints.
    /// IMPORTANT: These tests run against deployed environments - only run in CI/CD.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// TODO: Replace with your actual feature tests.
    /// </summary>
    [TestFixture]
    [Category("SystemTests")]
    public class ExamplesTests : TestBase
    {
        [Test]
        public async Task GetResources_WithValidToken_ReturnsSuccess()
        {
            // Arrange
            var accessToken = await GetAccessTokenAsync();
            var request = new GetResourcesRequest { AuthorizationToken = accessToken };

            // Act
            var response = await TemplateApiProvider.GetResourcesAsync(request);

            // Assert
            response.ShouldNotBeNull();
            response.IsSuccessStatusCode.ShouldBeTrue();
        }

    }
}
