using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ToDoApp.Models
{
    public class ViewToDoList
    {
        public int? ListID {  get; set; }
        public required string ListName { get; set; }
        public List<ViewToDoTasks>? Tasks { get; set; } 
    }
    public class ViewToDoTasks
    {
        public int? TaskID {  get; set; }
        public required string TaskName { get; set; }
        public DateTime? TaskDueDate { get; set; }
    }
}
