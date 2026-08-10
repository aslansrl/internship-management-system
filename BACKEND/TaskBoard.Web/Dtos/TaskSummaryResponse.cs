namespace TaskBoard.Web.Dtos;

public sealed record TaskSummaryResponse(
    int Total,
    int Open,
    int InProgress,
    int Completed)
{
    public static TaskSummaryResponse Empty { get; } = new(0, 0, 0, 0);
}
