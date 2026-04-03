import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/enviroments/enviroment';
import { TableModel } from '../models/table.model';
import { ReturnResult } from '../models/return-result';

@Injectable({ providedIn: 'root' })
export class TableManagementService {
  baseUrl = environment.apiTableManagement;

  constructor(private http: HttpClient) {}

  getAllTables(): Observable<ReturnResult<TableModel[]>> {
    return this.http.get<ReturnResult<TableModel[]>>(`${this.baseUrl}/all-tables`);
  }

  saveTable(model: TableModel): Observable<ReturnResult<TableModel>> {
    return this.http.post<ReturnResult<TableModel>>(`${this.baseUrl}/save-table`, model);
  }

  deleteTables(ids: string[]): Observable<ReturnResult<boolean>> {
    return this.http.post<ReturnResult<boolean>>(`${this.baseUrl}/delete-tables`, ids);
  }
}
