

namespace ProjectTaskTracker.Domain;

public class Project
{
    public Project()
    {
        TaskItems = new HashSet<TaskItem>();
    }
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public ICollection<TaskItem> TaskItems { get; set; }
}
