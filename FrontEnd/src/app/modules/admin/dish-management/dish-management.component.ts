import { Component, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MessageService } from 'primeng/api';
import { Table } from 'primeng/table';
import { DishModel } from '../../shared/models/dish.model';
import { DishManagementService } from '../../shared/services/dish-management.service';
import { ConfirmModalComponent } from '../../shared/components/confirm-modal/confirm-modal.component';
import { TblActionType } from '../../shared/enum/tbl-action-type.enum';
import { AddEditDishComponent } from './add-edit-dish/add-edit-dish.component';

@Component({
  selector: 'app-dish-management',
  templateUrl: './dish-management.component.html',
  styleUrls: ['./dish-management.component.scss']
})
export class DishManagementComponent implements OnInit {
  dataTable: DishModel[] = [];
  selectedDishes: DishModel[] = [];
  loading = false;
  first = 0;
  rows = 10;

  constructor(
    private dishService: DishManagementService,
    private dialog: MatDialog,
    private messageService: MessageService
  ) {}

  ngOnInit(): void { this.refreshData(); }

  refreshData() {
    this.loading = true;
    this.dishService.getAllDishes().subscribe(res => {
      if (res.result) this.dataTable = res.result;
      this.loading = false;
    });
  }

  clear(table: Table) { table.clear(); }
  pageChange(event) { this.first = event.first; this.rows = event.rows; }

  formatCurrency(val: number): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val);
  }

  addEditDish(model?: DishModel) {
    const ref = this.dialog.open(AddEditDishComponent, {
      disableClose: true, height: '100vh', width: '560px',
      backdropClass: 'custom-backdrop', hasBackdrop: true, autoFocus: false,
      data: { model: model ?? null, action: !model ? TblActionType.Add : TblActionType.Edit }
    });
    ref.afterClosed().subscribe(res => { if (res) this.refreshData(); });
  }

  deleteDish(model: DishModel) {
    if (!model) return;
    const ref = this.dialog.open(ConfirmModalComponent, {
      width: 'auto', height: 'auto', backdropClass: 'custom-backdrop', hasBackdrop: true, autoFocus: false,
      data: { message: `Bạn muốn xóa món "${model.dishName}"?` }
    });
    ref.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.dishService.deleteDishes([model.id]).subscribe(res => {
        if (res.result) {
          this.messageService.add({ key: 'toast1', severity: 'success', summary: 'Thành công', detail: 'Xóa món ăn thành công!', life: 2000 });
          this.refreshData();
        }
      });
    });
  }
}
