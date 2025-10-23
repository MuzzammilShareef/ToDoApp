import { Component, OnInit } from '@angular/core';
import { TodoService } from '../todo.service';

@Component({
  selector: 'app-todo',
  templateUrl: './todo.component.html',
  styleUrls: ['./todo.component.css']
})
export class TodoComponent implements OnInit {
  todos: any[] = [];
  selectedList: any = null;
  isEditingList = false;

  showAddListInput = false;
  showAddTaskForm = false;
  showConfirm = false;
  confirmMessage = '';
  pendingDeleteId: number | null = null;
  pendingDeleteTaskId: number | null = null;

  newListName = '';
  newTaskName = '';
  newTaskDueDate = '';

  constructor(private todoService: TodoService) {}

  ngOnInit(): void {
    this.loadTodos();
  }

  loadTodos(): void {
    this.todoService.getAllLists().subscribe(data => {
      this.todos = data;
      this.selectedList = null;
      this.isEditingList = false;
    });
  }

  selectList(list: any): void {
    this.todoService.getListById(list.listId).subscribe(data => {
      this.selectedList = {
        ...data,
        tasks: data.tasks || []
      };
      this.isEditingList = false;
    });
  }

  addList(): void {
    if (!this.newListName.trim()) return;
    const newList = { listName: this.newListName, tasks: [] };
    this.todoService.createList(newList).subscribe(() => {
      this.newListName = '';
      this.showAddListInput = false;
      this.loadTodos();
    });
  }

  startEditList(todo: any): void {
    this.todoService.getListById(todo.listId).subscribe(data => {
      this.selectedList = {
        ...data,
        tasks: data.tasks || []
      };
      this.isEditingList = true;
    });
  }

  saveListEdit(): void {
    if (!this.selectedList) return;
    const toSave = {
      listID: this.selectedList.listId,
      listName: this.selectedList.listName,
      tasks: this.selectedList.tasks.map((t: any) => ({
        taskID: t.taskId || 0,
        taskName: t.taskName,
        taskDueDate: t.taskDueDate
      }))
    };
    this.todoService.updateList(toSave).subscribe(() => {
      this.isEditingList = false;
      this.loadTodos();
    });
  }

  cancelEditList(): void {
    this.isEditingList = false;
    this.selectedList = null;
  }

  confirmDeleteList(listId: number): void {
    this.showConfirm = true;
    this.confirmMessage = 'Are you sure you want to delete this list?';
    this.pendingDeleteId = listId;
    this.pendingDeleteTaskId = null;
  }

  deleteList(listId: number): void {
    this.todoService.deleteList(listId).subscribe(() => {
      if (this.selectedList?.listId === listId) {
        this.selectedList = null;
      }
      this.loadTodos();
    });
  }

addTask(): void {
  if (!this.selectedList || !this.newTaskName.trim()) return;

  let dueDate = this.newTaskDueDate ? new Date(this.newTaskDueDate) : new Date();
  if (dueDate.toDateString() === new Date().toDateString()) {
    dueDate.setDate(dueDate.getDate() + 1);
  }

  console.log('Creating task:', this.selectedList.listId, this.newTaskName, dueDate);

  this.todoService.createTask(this.selectedList.listId, this.newTaskName, dueDate).subscribe({
    next: (response) => {
      console.log('Task created successfully:', response);
      this.newTaskName = '';
      this.newTaskDueDate = '';
      this.showAddTaskForm = false;
      this.selectList(this.selectedList);
    },
    error: (error) => {
      console.error('Error creating task:', error);
      alert('Failed to create task: ' + error.message);
    }
  });
}


  confirmDeleteTask(taskId: number): void {
    this.showConfirm = true;
    this.confirmMessage = 'Are you sure you want to delete this task?';
    this.pendingDeleteTaskId = taskId;
    this.pendingDeleteId = null;
  }

  deleteTask(taskId: number): void {
    if (!this.selectedList) return;
    
    this.todoService.deleteTask(taskId).subscribe(() => {
      this.selectList(this.selectedList);
    });
  }

  onConfirmYes(): void {
    if (this.pendingDeleteId) {
      this.deleteList(this.pendingDeleteId);
      this.pendingDeleteId = null;
    } else if (this.pendingDeleteTaskId !== null) {
      this.deleteTask(this.pendingDeleteTaskId);
      this.pendingDeleteTaskId = null;
    }
    this.showConfirm = false;
  }

  onConfirmNo(): void {
    this.showConfirm = false;
    this.pendingDeleteId = null;
    this.pendingDeleteTaskId = null;
  }
}
