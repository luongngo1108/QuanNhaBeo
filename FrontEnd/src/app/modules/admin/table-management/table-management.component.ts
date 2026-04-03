import { Component, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MessageService } from 'primeng/api';
import { Table } from 'primeng/table';
import { TableModel } from '../../shared/models/table.model';
import { TableManagementService } from '../../shared/services/table-management.service';
import { BranchManagementService } from '../../shared/services/branch-management.service';
import { BranchModel } from '../../shared/models/branch.model';
import { ConfirmModalComponent } from '../../shared/components/confirm-modal/confirm-modal.component';
import { TblActionType } from '../../shared/enum/tbl-action-type.enum';
import { AddEditTableComponent } from './add-edit-table/add-edit-table.component';

@Component({
  selector: 'app-table-management',
  templateUrl: './table-management.component.html',
  styleUrls: ['./table-management.component.scss']
})
export class TableManagementComponent implements OnInit {
  dataTable: TableModel[] = [];
  branches: BranchModel[] = [];
  selectedTables: TableModel[] = [];
  loading = false;
  first = 0;
  rows = 10;

  statusOptions = [
    { label: 'Trống', value: 'Available' },
    { label: 'Đang dùng', value: 'Occupied' },
    { label: 'Đặt trước', value: 'Reserved' }
  ];

  constructor(
    private tableService: TableManagementService,
    private branchService: BranchManagementService,
    private dialog: MatDialog,
    private messageService: MessageService
  ) {}

  ngOnInit(): void {
    this.refreshData();
    this.branchService.getAllBranches().subscribe(res => { if (res.result) this.branches = res.result; });
  }

  refreshData() {
    this.loading = true;
    this.tableService.getAllTables().subscribe(res => {
      if (res.result) this.dataTable = res.result;
      this.loading = false;
    });
  }

  clear(table: Table) { table.clear(); }
  pageChange(event) { this.first = event.first; this.rows = event.rows; }

  getStatusSeverity(status: string): string {
    switch (status) {
      case 'Available': return 'success';
      case 'Occupied': return 'danger';
      case 'Reserved': return 'warning';
      default: return 'info';
    }
  }

  getStatusLabel(status: string): string {
    const opt = this.statusOptions.find(x => x.value === status);
    return opt ? opt.label : status;
  }

  addEditTable(model?: TableModel) {
    const ref = this.dialog.open(AddEditTableComponent, {
      disableClose: true, height: '100vh', width: '520px',
      backdropClass: 'custom-backdrop', hasBackdrop: true, autoFocus: false,
      data: { model: model ?? null, action: !model ? TblActionType.Add : TblActionType.Edit, branches: this.branches }
    });
    ref.afterClosed().subscribe(res => { if (res) this.refreshData(); });
  }

  deleteTable(model: TableModel) {
    if (!model) return;
    const ref = this.dialog.open(ConfirmModalComponent, {
      width: 'auto', height: 'auto', backdropClass: 'custom-backdrop', hasBackdrop: true, autoFocus: false,
      data: { message: `Bạn muốn xóa bàn "${model.tableName}"?` }
    });
    ref.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.tableService.deleteTables([model.id]).subscribe(res => {
        if (res.result) {
          this.messageService.add({ key: 'toast1', severity: 'success', summary: 'Thành công', detail: 'Xóa bàn thành công!', life: 2000 });
          this.refreshData();
        }
      });
    });
  }
}
