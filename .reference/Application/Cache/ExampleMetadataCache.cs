using System.Collections.Generic;

namespace dor-ctyech-mvp7.Application.Cache
{
    /// <summary>
    /// TODO: Rename this class to match your cached data (e.g., ProductMetadataCache).
    /// 
    /// Static cache for frequently accessed metadata.
    /// This cache is populated by the ExampleMetadataCacheLoaderJob and refreshed periodically.
    /// 
    /// Usage patterns:
    /// 1. Define readonly properties for cached data
    /// 2. Include lookup dictionaries for O(1) access by primary key
    /// 3. Include reverse-index dictionaries for O(1) access by foreign/relationship keys
    /// 4. Use record type for immutability
    /// 
    /// IMPORTANT — Reverse-index optimization:
    /// When items have a many-to-many or one-to-many relationship via a list property
    /// (e.g., each item has a list of OwnerIds, TagIds, CategoryIds, AdminGcids, etc.),
    /// build a reverse-index dictionary at cache load time so consumers get O(1) lookups
    /// instead of O(N) scans with LINQ .Where() filters.
    /// 
    /// Example — primary key lookup:
    /// <code>
    /// IReadOnlyDictionary&lt;int, CryptoMetadataItem&gt; CryptoIdToCryptoMetadata
    /// </code>
    /// 
    /// Example — reverse-index for relationship keys:
    /// <code>
    /// // Each application has List&lt;int&gt; AdminGcids → build reverse index
    /// IReadOnlyDictionary&lt;int, IReadOnlyList&lt;ApplicationData&gt;&gt; GcidToApplications
    /// // Lookup: cache.GcidToApplications.TryGetValue(gcid, out var apps)  → O(1)
    /// // Instead of: cache.Applications.Where(a => a.AdminGcids.Contains(gcid))  → O(N)
    /// </code>
    /// </summary>
    public sealed record ExampleMetadataCache(
        IReadOnlyList<ExampleItem> Items,
        IReadOnlyDictionary<string, ExampleItem> ItemById,
        IReadOnlyDictionary<string, IReadOnlyList<ExampleItem>> CategoryToItems);

    /// <summary>
    /// TODO: Replace with your actual cached item type or move to Infrastructure/Dto.
    /// </summary>
    public sealed record ExampleItem(
        string Id,
        string Name,
        string Description,
        List<string> CategoryIds);
}
