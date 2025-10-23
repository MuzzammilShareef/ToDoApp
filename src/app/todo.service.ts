import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class TodoService {
  private apiUrl = 'https://localhost:7259/api/'; // Set to your .NET backend address
  private taskApiUrl = 'https://localhost:7259/api/TaskTBLs/';

  constructor(private http: HttpClient) {}

  // Get all lists
  getAllLists(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}EF_GetAllList`);
  }

  // Get a list by ID
  getListById(listId: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}EF_GetListByID`, {
      params: { ListID: listId }
    });
  }

  // Create new list (+tasks)
  createList(toDoList: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}EF_CreateList`, toDoList);
  }

  // Update a list (+tasks)
  updateList(toDoList: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}EF_UpdateList`, toDoList); // Endpoint uses POST
  }

  // Delete a list
  deleteList(listId: number): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}EF_DeleteList`, null, {
      params: { ListID: listId }
    });
  }

  deleteTask(taskId: number): Observable<any> {
    return this.http.post<any>(`${this.taskApiUrl}DeleteTask`, null, {
      params: { TaskID: taskId }
    });
  }

  createTask(listId: number, taskName: string, taskDueDate: Date): Observable<any> {
    return this.http.post<any>(`${this.taskApiUrl}CreateTask`, null, {
      params: {
        ListID: listId.toString(),
        TaskName: taskName,
        TaskDueDate: taskDueDate.toISOString()
      }
    });
  }

  getTaskById(taskId: number): Observable<any> {
    return this.http.post<any>(`${this.taskApiUrl}GetTaskByID`, null, {
      params: { TaskID: taskId }
    });
  }


}
