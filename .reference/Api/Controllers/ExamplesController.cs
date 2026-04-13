using System.Linq;
using System.Net;
using System.Threading.Tasks;
using eToro.Infrastructure.Auth.Sts.Mvc.Attributes;
using eToro.Infrastructure.Auth.Sts.Mvc.Extensions;
using Microsoft.AspNetCore.Mvc;
using dor-ctyech-mvp7.Api.ActionFilters.Admin;
using dor-ctyech-mvp7.Api.Dto.Requests;
using dor-ctyech-mvp7.Api.Dto.Responses;
using dor-ctyech-mvp7.Api.Extensions;
using dor-ctyech-mvp7.Application.Dto.Parameters;
using dor-ctyech-mvp7.Application.Services.Interfaces;

namespace dor-ctyech-mvp7.Api.Controllers
{
    /// <summary>
    /// EXAMPLE: Demonstrates all API patterns per constitution standards.
    /// Includes: full CRUD operations (GET list, GET detail, POST create, PUT update, DELETE),
    /// API key authentication, and pagination (cursor &amp; offset).
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// TODO: Replace with your actual controllers following these patterns.
    /// </summary>
    [Route("api/v1/examples")]
    [ApiController]
    [Produces("application/json")]
    public sealed class ExamplesController : ControllerBase
    {
        private readonly IExamplesService _service;

        public ExamplesController(IExamplesService service)
        {
            _service = service;
        }

        #region Basic CRUD Examples

        /// <summary>
        /// EXAMPLE: Gets all resources for the authenticated user.
        /// Demonstrates basic GET list endpoint with authentication.
        /// </summary>
        /// <returns>List of resources.</returns>
        /// <response code="200">Returns the resources.</response>
        /// <response code="401">Invalid or missing Authorization header.</response>
        [HttpGet("resources")]
        [Authentication]
        [ProducesResponseType(typeof(GetResourcesResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetResources()
        {
            var authResult = Request.GetAuthenticationResult();
            var parameters = new GetResourcesParameters
            {
                AuthorizationToken = authResult.AccessToken
            };
            var result = await _service.GetResourcesAsync(parameters);

            return Ok(result.Externalize());
        }

        /// <summary>
        /// EXAMPLE: Gets a specific resource by ID.
        /// Demonstrates GET single item with path parameter and optional query params.
        /// </summary>
        /// <param name="request">The request containing the resource ID.</param>
        /// <returns>The resource details.</returns>
        /// <response code="200">Returns the resource.</response>
        /// <response code="401">Invalid or missing Authorization header.</response>
        /// <response code="404">Resource not found.</response>
        [HttpGet("resources/{resourceId}")]
        [Authentication]
        [ProducesResponseType(typeof(GetResourceDetailResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetResourceDetail(GetResourceDetailRequest request)
        {
            request.Validate();

            var authResult = Request.GetAuthenticationResult();
            var parameters = request.Internalize(authResult.AccessToken);
            var result = await _service.GetResourceDetailAsync(parameters);

            return Ok(result.Externalize());
        }

        /// <summary>
        /// EXAMPLE: Creates a new resource.
        /// Demonstrates POST endpoint with [FromBody] on DTO Body property (NOT on method parameter).
        /// Uses Created("", response) when no GET-by-ID endpoint returns the exact resource.
        /// </summary>
        /// <param name="request">The create resource request containing the body.</param>
        /// <returns>The created resource.</returns>
        /// <response code="201">Resource created successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="401">Invalid or missing Authorization header.</response>
        [HttpPost("resources")]
        [Authentication]
        [ProducesResponseType(typeof(CreateResourceResponse), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CreateResource(CreateResourceRequest request)
        {
            request.Validate();
            var gcid = Request.GetAuthenticationResult().Gcid;
            var parameters = request.Internalize(gcid);
            var result = await _service.CreateResourceAsync(parameters);

            return Created("", result.Externalize());
        }

        /// <summary>
        /// EXAMPLE: Updates an existing resource.
        /// Demonstrates PUT endpoint with path parameter and body.
        /// </summary>
        /// <param name="request">The update resource request containing the resource ID and body.</param>
        /// <returns>The updated resource.</returns>
        /// <response code="200">Resource updated successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="401">Invalid or missing Authorization header.</response>
        /// <response code="404">Resource not found or user is not the owner.</response>
        [HttpPut("resources/{resourceId}")]
        [Authentication]
        [ProducesResponseType(typeof(UpdateResourceResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> UpdateResource(UpdateResourceRequest request)
        {
            request.Validate();

            var gcid = Request.GetAuthenticationResult().Gcid;
            var parameters = request.Internalize(gcid);
            var result = await _service.UpdateResourceAsync(parameters);

            return Ok(result.Externalize());
        }

        /// <summary>
        /// EXAMPLE: Deletes a resource.
        /// Demonstrates DELETE endpoint returning 204 No Content.
        /// </summary>
        /// <param name="request">The delete resource request containing the resource ID.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">Resource deleted successfully.</response>
        /// <response code="401">Invalid or missing Authorization header.</response>
        /// <response code="404">Resource not found or user is not the owner.</response>
        [HttpDelete("resources/{resourceId}")]
        [Authentication]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> DeleteResource(DeleteResourceRequest request)
        {
            request.Validate();

            var gcid = Request.GetAuthenticationResult().Gcid;
            var parameters = request.Internalize(gcid);

            await _service.DeleteResourceAsync(parameters);

            return NoContent();
        }

        #endregion

        #region API Key Authentication Examples

        /// <summary>
        /// EXAMPLE: Gets resource summary (backend-to-backend, API key required).
        /// Demonstrates [AdminActionFilter] pattern for endpoints called by other services.
        /// Unlike [Authentication] endpoints, there is no STS token and no GCID from auth.
        /// </summary>
        /// <param name="request">Request with resource ID from route.</param>
        /// <returns>Resource summary data.</returns>
        /// <response code="200">Resource summary retrieved successfully.</response>
        /// <response code="400">Invalid resource ID.</response>
        /// <response code="401">Missing or invalid X-Api-Key header.</response>
        [HttpGet("resources/{resourceId}/summary")]
        [AdminActionFilter]
        [ProducesResponseType(typeof(GetResourceSummaryResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        public IActionResult GetResourceSummary(GetResourceSummaryRequest request)
        {
            request.Validate();
            var parameters = request.Internalize();
            var result = _service.GetResourceSummary(parameters);
            return Ok(result.Externalize());
        }

        #endregion

        #region Pagination Examples

        /// <summary>
        /// EXAMPLE: Cursor-based pagination (RECOMMENDED for large datasets).
        /// Default pageSize: 50, Maximum: 100.
        /// Uses opaque token for efficient forward navigation.
        /// </summary>
        [HttpGet("items/cursor")]
        [Authentication]
        [ProducesResponseType(typeof(GetExampleItemsCursorResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetItemsWithCursorPagination(GetExampleItemsCursorRequest request)
        {
            request.Validate();
            var authResult = Request.GetAuthenticationResult();

            var result = await _service.GetItemsWithCursorAsync(new GetExampleItemsCursorParameters
            {
                AuthorizationToken = authResult.AccessToken,
                PageSize = request.PageSize ?? 50,
                PageToken = request.PageToken
            });

            return Ok(new GetExampleItemsCursorResponse
            {
                Items = result.Items.Select(i => new ExampleItem { Id = i.Id, Name = i.Name, Description = i.Description }).ToList(),
                Pagination = new CursorPaginationMetadata
                {
                    PageSize = request.PageSize ?? 50,
                    NextPageToken = result.NextPageToken,
                    HasNext = result.HasNext
                }
            });
        }

        /// <summary>
        /// EXAMPLE: Offset-based pagination (for smaller datasets with total count).
        /// Default pageSize: 50, Maximum: 100.
        /// Allows jumping to specific pages.
        /// </summary>
        [HttpGet("items/offset")]
        [Authentication]
        [ProducesResponseType(typeof(GetExampleItemsOffsetResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetItemsWithOffsetPagination(GetExampleItemsOffsetRequest request)
        {
            request.Validate();
            var authResult = Request.GetAuthenticationResult();

            var result = await _service.GetItemsWithOffsetAsync(new GetExampleItemsOffsetParameters
            {
                AuthorizationToken = authResult.AccessToken,
                Page = request.Page ?? 1,
                PageSize = request.PageSize ?? 50
            });

            return Ok(new GetExampleItemsOffsetResponse
            {
                Items = result.Items.Select(i => new ExampleItem { Id = i.Id, Name = i.Name, Description = i.Description }).ToList(),
                Pagination = new OffsetPaginationMetadata
                {
                    Page = request.Page ?? 1,
                    PageSize = request.PageSize ?? 50,
                    TotalCount = result.TotalCount,
                    HasNext = result.HasNext
                }
            });
        }

        #endregion
    }
}
