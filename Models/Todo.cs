namespace API1.Models;

public class Todo
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsCompleted { get; set; }

    public Todo(int id, string name, bool isCompleted)
    {
        this.Id = id;
        this.Name = name;
        this.IsCompleted = isCompleted;
    }
}
