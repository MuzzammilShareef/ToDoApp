namespace ToDoApp.Models
{
    public class CreateToDoList
    {
        public required string ListName { get; set; }
        public List<CreateToDoTask>? Tasks { get; set; }
    }
    public class CreateToDoTask
    {
        public required string TaskName { get; set; }
        public DateTime? TaskDueDate { get; set; }
    }

}
