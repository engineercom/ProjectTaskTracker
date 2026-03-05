

namespace ProjectTaskTracker.Domain;

public class Category
{
    public Category()
    {
        Projects = new HashSet<Project>();
    }
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<Project> Projects { get; set; }
}
