namespace TaskBoard.Web.Dtos;

public sealed record TaskPageResponse(
    IReadOnlyList<TaskResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    TaskSummaryResponse Summary);
