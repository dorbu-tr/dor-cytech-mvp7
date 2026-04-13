using System;
using eToro.Infrastructure.Providers.DocumentDb.Cosmos.Entities.Abstract;
using Newtonsoft.Json;

namespace dor-ctyech-mvp7.Infrastructure.Repositories.Dto.Documents
{
    /// <summary>
    /// EXAMPLE: Document model for Cosmos DB storage.
    /// Inherits from DocumentBase which provides Id, TTL, and Timestamp.
    /// TODO: Replace with your actual document model.
    /// This file will be deleted during Phase 7 Template Cleanup.
    /// </summary>
    public class ExampleDocument : DocumentBase
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("createdByGcid")]
        public int CreatedByGcid { get; set; }

        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
    }
}
