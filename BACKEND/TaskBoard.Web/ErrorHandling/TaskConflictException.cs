namespace TaskBoard.Web.ErrorHandling;

public sealed class TaskConflictException(int taskId) : Exception(
    $"{taskId} numaralı görev başka bir işlem tarafından güncellendi. Güncel verileri yükleyip tekrar deneyin.")
{
}
