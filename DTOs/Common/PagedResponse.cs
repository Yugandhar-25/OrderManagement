namespace OrderManagement.Api.DTOs.Common
{
    public record PagedResponse<T>  //generic response wrapper for all entities
    {
        public IEnumerable<T> Items { get; init; } = [];
        public int PageSize { get; init; }
        public int? NextCursor { get; init; }
    }
}
