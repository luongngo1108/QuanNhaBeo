import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/enviroments/enviroment';
import { DishModel } from '../models/dish.model';
import { ReturnResult } from '../models/return-result';

@Injectable({ providedIn: 'root' })
export class DishManagementService {
  baseUrl = environment.apiDishManagement;

  constructor(private http: HttpClient) {}

  getAllDishes(): Observable<ReturnResult<DishModel[]>> {
    return this.http.get<ReturnResult<DishModel[]>>(`${this.baseUrl}/all-dishes`);
  }

  saveDish(model: DishModel): Observable<ReturnResult<DishModel>> {
    return this.http.post<ReturnResult<DishModel>>(`${this.baseUrl}/save-dish`, model);
  }

  deleteDishes(ids: string[]): Observable<ReturnResult<boolean>> {
    return this.http.post<ReturnResult<boolean>>(`${this.baseUrl}/delete-dishes`, ids);
  }
}
