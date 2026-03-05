

namespace ProjectTaskTracker.Domain;

public class DashboardSummaryDto
{
    public int TotalProjects { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
}
