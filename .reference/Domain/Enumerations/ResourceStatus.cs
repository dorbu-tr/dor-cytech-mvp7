namespace dor-ctyech-mvp7.Domain.Enumerations
{
    /// <summary>
    /// Example enumeration for resource status.
    /// TODO: Replace with your actual domain enumerations.
    /// Domain layer should contain ONLY enumerations - no DTOs, no external dependencies.
    /// </summary>
    public enum ResourceStatus
    {
        /// <summary>
        /// Resource is pending.
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Resource is active.
        /// </summary>
        Active = 1,

        /// <summary>
        /// Resource is inactive.
        /// </summary>
        Inactive = 2,

        /// <summary>
        /// Resource has an error.
        /// </summary>
        Error = 3
    }
}
