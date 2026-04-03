import { Component, OnInit } from '@angular/core';
import { MessageService } from 'primeng/api';
import { DishModel } from '../../shared/models/dish.model';
import { TableModel } from '../../shared/models/table.model';
import { OrderDetailItem, OrderModel, CreateOrderDTO } from '../../shared/models/order.model';
import { DishManagementService } from '../../shared/services/dish-management.service';
import { TableManagementService } from '../../shared/services/table-management.service';
import { OrderManagementService } from '../../shared/services/order-management.service';

@Component({
  selector: 'app-order-management',
  templateUrl: './order-management.component.html',
  styleUrls: ['./order-management.component.scss']
})
export class OrderManagementComponent implements OnInit {
  // Data
  allDishes: DishModel[] = [];
  filteredDishes: DishModel[] = [];
  allTables: TableModel[] = [];
  currentOrders: OrderModel[] = [];

  // Selected state
  selectedTable: TableModel = null;
  cartItems: { dish: DishModel; quantity: number; note: string }[] = [];

  // Filter/Search
  searchDish = '';
  selectedCategory = '';
  categories: string[] = [];

  // Paging for order history
  historyOrders: OrderModel[] = [];

  loading = false;
  submitting = false;

  // Logged-in employee ID (placeholder — should come from auth)
  get currentEmployeeId(): string {
    try {
      const userStr = localStorage.getItem('currentUser');
      if (userStr) {
        const user = JSON.parse(userStr);
        return user?.id || user?.Id || '';
      }
    } catch {}
    return '00000000-0000-0000-0000-000000000000';
  }

  constructor(
    private dishService: DishManagementService,
    private tableService: TableManagementService,
    private orderService: OrderManagementService,
    private messageService: MessageService
  ) {}

  ngOnInit(): void {
    this.loadDishes();
    this.loadTables();
    this.loadAllOrders();
  }

  loadDishes() {
    this.dishService.getAllDishes().subscribe(res => {
      if (res.result) {
        this.allDishes = res.result.filter(d => d.isAvailable);
        this.filteredDishes = [...this.allDishes];
        const cats = [...new Set(this.allDishes.map(d => d.category).filter(Boolean))];
        this.categories = cats;
      }
    });
  }

  loadTables() {
    this.tableService.getAllTables().subscribe(res => {
      if (res.result) this.allTables = res.result;
    });
  }

  loadAllOrders() {
    this.orderService.getAllOrders().subscribe(res => {
      if (res.result) this.historyOrders = res.result;
    });
  }

  filterDishes() {
    let list = this.allDishes;
    if (this.selectedCategory) list = list.filter(d => d.category === this.selectedCategory);
    if (this.searchDish) {
      const q = this.searchDish.toLowerCase();
      list = list.filter(d => d.dishName?.toLowerCase().includes(q) || d.dishCode?.toLowerCase().includes(q));
    }
    this.filteredDishes = list;
  }

  selectTable(table: TableModel) {
    this.selectedTable = table;
    this.cartItems = [];
    // Load existing pending orders for this table
    this.orderService.getOrdersByTable(table.id).subscribe(res => {
      this.currentOrders = res.result || [];
    });
  }

  addToCart(dish: DishModel) {
    const existing = this.cartItems.find(c => c.dish.id === dish.id);
    if (existing) {
      existing.quantity++;
    } else {
      this.cartItems.push({ dish, quantity: 1, note: '' });
    }
  }

  incrementQty(item: { dish: DishModel; quantity: number; note: string }) { item.quantity++; }

  decrementQty(item: { dish: DishModel; quantity: number; note: string }) {
    if (item.quantity > 1) item.quantity--;
    else this.removeFromCart(item);
  }

  removeFromCart(item: { dish: DishModel; quantity: number; note: string }) {
    this.cartItems = this.cartItems.filter(c => c !== item);
  }

  get cartTotal(): number {
    return this.cartItems.reduce((sum, c) => sum + (c.dish.price * c.quantity), 0);
  }

  get cartTotalFormatted(): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(this.cartTotal);
  }

  formatCurrency(val: number): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0);
  }

  getTableStatusSeverity(status: string): string {
    switch (status) {
      case 'Available': return 'success';
      case 'Occupied': return 'danger';
      case 'Reserved': return 'warning';
      default: return 'info';
    }
  }

  getTableStatusLabel(status: string): string {
    switch (status) {
      case 'Available': return 'Trống';
      case 'Occupied': return 'Đang dùng';
      case 'Reserved': return 'Đặt trước';
      default: return status;
    }
  }

  getOrderStatusSeverity(status: string): string {
    switch (status) {
      case 'Pending': return 'warning';
      case 'Paid': return 'success';
      case 'Cancelled': return 'danger';
      default: return 'info';
    }
  }

  submitOrder() {
    if (!this.selectedTable || this.cartItems.length === 0) return;
    this.submitting = true;

    const dto: CreateOrderDTO = {
      tableId: this.selectedTable.id,
      employeeId: this.currentEmployeeId,
      note: '',
      orderDetails: this.cartItems.map(c => ({
        dishId: c.dish.id,
        quantity: c.quantity,
        note: c.note || ''
      }))
    };

    this.orderService.createOrder(dto).subscribe(res => {
      if (res.result) {
        this.messageService.add({ key: 'toast1', severity: 'success', summary: 'Thành công', detail: 'Đặt món thành công!', life: 2000 });
        this.cartItems = [];
        this.loadTables();
        this.loadAllOrders();
        // Refresh current table orders
        this.orderService.getOrdersByTable(this.selectedTable.id).subscribe(r => {
          this.currentOrders = r.result || [];
        });
      } else {
        this.messageService.add({ key: 'toast1', severity: 'error', summary: 'Lỗi', detail: res.message, life: 3000 });
      }
    }).add(() => this.submitting = false);
  }

  payOrder(order: OrderModel) {
    this.orderService.payOrder(order.id).subscribe(res => {
      if (res.result) {
        this.messageService.add({ key: 'toast1', severity: 'success', summary: 'Thanh toán', detail: 'Thanh toán thành công!', life: 2000 });
        this.loadTables();
        this.loadAllOrders();
        if (this.selectedTable) {
          this.orderService.getOrdersByTable(this.selectedTable.id).subscribe(r => {
            this.currentOrders = r.result || [];
          });
        }
      }
    });
  }

  cancelOrder(order: OrderModel) {
    this.orderService.cancelOrder(order.id).subscribe(res => {
      if (res.result) {
        this.messageService.add({ key: 'toast1', severity: 'warn', summary: 'Hủy đơn', detail: 'Đã hủy đơn!', life: 2000 });
        this.loadTables();
        this.loadAllOrders();
        if (this.selectedTable) {
          this.orderService.getOrdersByTable(this.selectedTable.id).subscribe(r => {
            this.currentOrders = r.result || [];
          });
        }
      }
    });
  }
}
