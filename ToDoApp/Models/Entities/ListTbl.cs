using System;
using System.Collections.Generic;

namespace ToDoApp.Models.Entities;

public partial class ListTbl
{
    public int ListId { get; set; }

    public string ListName { get; set; } = null!;

    public DateTime ListCreatedOn { get; set; }

    public DateTime? ListModifiedOn { get; set; }

    public bool ListIsDeleted { get; set; }

    public bool ListIsModified { get; set; }

    public virtual ICollection<TaskTbl> TaskTbls { get; set; } = new List<TaskTbl>();
}
