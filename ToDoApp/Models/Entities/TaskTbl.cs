using System;
using System.Collections.Generic;

namespace ToDoApp.Models.Entities;

public partial class TaskTbl
{
    public int TaskId { get; set; }

    public string TaskName { get; set; } = null!;

    public bool TaskIsComplete { get; set; }

    public DateTime TaskCreatedOn { get; set; }

    public DateTime? TaskDueDate { get; set; }

    public int? ListId { get; set; }

    public bool TaskIsDeleted { get; set; }

    public bool TaskIsModified { get; set; }

    public DateTime? TaskModifiedOn { get; set; }

    public virtual ListTbl? List { get; set; }
}
