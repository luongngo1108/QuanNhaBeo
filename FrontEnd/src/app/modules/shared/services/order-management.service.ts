import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/enviroments/enviroment';
import { CreateOrderDTO, OrderModel } from '../models/order.model';
import { ReturnResult } from '../models/return-result';

@Injectable({ providedIn: 'root' })
export class OrderManagementService {
  baseUrl = environment.apiOrderManagement;

  constructor(private http: HttpClient) {}

  getAllOrders(): Observable<ReturnResult<OrderModel[]>> {
    return this.http.get<ReturnResult<OrderModel[]>>(`${this.baseUrl}/all-orders`);
  }

  getOrderById(id: string): Observable<ReturnResult<OrderModel>> {
    return this.http.get<ReturnResult<OrderModel>>(`${this.baseUrl}/${id}`);
  }

  getOrdersByTable(tableId: string): Observable<ReturnResult<OrderModel[]>> {
    return this.http.get<ReturnResult<OrderModel[]>>(`${this.baseUrl}/by-table/${tableId}`);
  }

  createOrder(dto: CreateOrderDTO): Observable<ReturnResult<OrderModel>> {
    return this.http.post<ReturnResult<OrderModel>>(`${this.baseUrl}/create-order`, dto);
  }

  payOrder(orderId: string): Observable<ReturnResult<OrderModel>> {
    return this.http.post<ReturnResult<OrderModel>>(`${this.baseUrl}/pay-order/${orderId}`, {});
  }

  cancelOrder(orderId: string): Observable<ReturnResult<OrderModel>> {
    return this.http.post<ReturnResult<OrderModel>>(`${this.baseUrl}/cancel-order/${orderId}`, {});
  }

  deleteOrders(ids: string[]): Observable<ReturnResult<boolean>> {
    return this.http.post<ReturnResult<boolean>>(`${this.baseUrl}/delete-orders`, ids);
  }
}
