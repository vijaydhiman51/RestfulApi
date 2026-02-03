public record PagedResponse<T>(
    IEnumerable<T> Data,
    PaginationMeta Pagination
);
