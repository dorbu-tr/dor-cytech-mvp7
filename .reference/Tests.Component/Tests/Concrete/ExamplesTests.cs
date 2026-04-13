using System.Net;
using eToro.Infrastructure.Providers.Rest.Exceptions;
using NUnit.Framework;
using Shouldly;
using dor-ctyech-mvp7.Tests.Common.Infrastructure.Providers.Dto.Requests;
using dor-ctyech-mvp7.Tests.Component.Constants;
using dor-ctyech-mvp7.Tests.Component.Tests.Abstract;

namespace dor-ctyech-mvp7.Tests.Component.Tests.Concrete
{
    /// <summary>
    /// EXAMPLE: Component tests for example endpoints.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// TODO: Replace with your actual feature tests following these patterns.
    /// </summary>
    [TestFixture]
    [Category("ComponentTests")]
    public class ExamplesTests : TestsBase
    {
        #region STS-Protected Endpoint Tests

        [Test]
        public async Task GetResources_ReturnsResourcesList()
        {
            // Arrange
            // TODO: Setup mock responses as needed

            // Act
            var response = await TemplateApiProvider.GetResourcesAsync();

            // Assert
            response.ShouldNotBeNull();
            response.IsSuccessStatusCode.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Resources.ShouldNotBeNull();
        }

        [Test]
        public async Task GetResourceDetail_WithValidId_ReturnsResource()
        {
            // Arrange
            var request = new GetResourceDetailRequest(TestConstants.DefaultResourceId);

            // Act
            var response = await TemplateApiProvider.GetResourceDetailAsync(request);

            // Assert
            response.ShouldNotBeNull();
            response.IsSuccessStatusCode.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ResourceId.ShouldBe(TestConstants.DefaultResourceId);
        }

        [Test]
        public async Task GetResourceDetail_WithNotFoundId_Returns404()
        {
            // Arrange
            var request = new GetResourceDetailRequest("not-found");

            // Act & Assert
            var ex = await Should.ThrowAsync<RestProviderRequestException>(
                TemplateApiProvider.GetResourceDetailAsync(request));

            ex.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }

        #endregion

        #region API Key-Protected Endpoint Tests

        [Test]
        public async Task GetResourceSummary_WithValidApiKey_ReturnsSuccess()
        {
            // Arrange
            var request = new GetResourceSummaryRequest(TestConstants.DefaultResourceId);

            // Act — pass API key, NOT STS token
            var response = await TemplateApiProvider.GetResourceSummaryAsync(request, TestConstants.ApiKey);

            // Assert
            response.ShouldNotBeNull();
            response.IsSuccessStatusCode.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ResourceId.ShouldBe(TestConstants.DefaultResourceId);
        }

        [Test]
        public async Task GetResourceSummary_WithInvalidApiKey_ReturnsUnauthorized()
        {
            // Arrange
            var request = new GetResourceSummaryRequest(TestConstants.DefaultResourceId);

            // Act & Assert — invalid key returns 401
            var ex = await Should.ThrowAsync<RestProviderRequestException>(
                TemplateApiProvider.GetResourceSummaryAsync(request, "wrong-key"));

            ex.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        }

        [Test]
        public async Task GetResourceSummary_WithMissingApiKey_ReturnsUnauthorized()
        {
            // Arrange
            var request = new GetResourceSummaryRequest(TestConstants.DefaultResourceId);

            // Act & Assert — empty key returns 401
            var ex = await Should.ThrowAsync<RestProviderRequestException>(
                TemplateApiProvider.GetResourceSummaryAsync(request, ""));

            ex.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        }

        #endregion
    }
}
