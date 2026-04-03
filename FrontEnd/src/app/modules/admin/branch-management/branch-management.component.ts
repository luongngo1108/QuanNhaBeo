import { Component, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MessageService } from 'primeng/api';
import { Table } from 'primeng/table';
import { BranchModel } from '../../shared/models/branch.model';
import { BranchManagementService } from '../../shared/services/branch-management.service';
import { ConfirmModalComponent } from '../../shared/components/confirm-modal/confirm-modal.component';
import { TblActionType } from '../../shared/enum/tbl-action-type.enum';
import { AddEditBranchComponent } from './add-edit-branch/add-edit-branch.component';

@Component({
  selector: 'app-branch-management',
  templateUrl: './branch-management.component.html',
  styleUrls: ['./branch-management.component.scss']
})
export class BranchManagementComponent implements OnInit {
  dataTable: BranchModel[] = [];
  selectedBranches: BranchModel[] = [];
  loading = false;
  first = 0;
  rows = 10;

  constructor(
    private branchService: BranchManagementService,
    private dialog: MatDialog,
    private messageService: MessageService
  ) {}

  ngOnInit(): void {
    this.refreshData();
  }

  refreshData() {
    this.loading = true;
    this.branchService.getAllBranches().subscribe(res => {
      if (res.result) this.dataTable = res.result;
      this.loading = false;
    });
  }

  clear(table: Table) { table.clear(); }

  pageChange(event) { this.first = event.first; this.rows = event.rows; }

  addEditBranch(model?: BranchModel) {
    const ref = this.dialog.open(AddEditBranchComponent, {
      disableClose: true,
      height: '100vh',
      width: '520px',
      backdropClass: 'custom-backdrop',
      hasBackdrop: true,
      autoFocus: false,
      data: {
        model: model ?? null,
        action: !model ? TblActionType.Add : TblActionType.Edit
      }
    });
    ref.afterClosed().subscribe(res => { if (res) this.refreshData(); });
  }

  deleteBranch(model: BranchModel) {
    if (!model) return;
    const ref = this.dialog.open(ConfirmModalComponent, {
      width: 'auto',
      height: 'auto',
      backdropClass: 'custom-backdrop',
      hasBackdrop: true,
      autoFocus: false,
      data: { message: `Bạn muốn xóa chi nhánh "${model.name}"?` }
    });
    ref.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.branchService.deleteBranches([model.id]).subscribe(res => {
        if (res.result) {
          this.messageService.add({ key: 'toast1', severity: 'success', summary: 'Thành công', detail: 'Xóa chi nhánh thành công!', life: 2000 });
          this.refreshData();
        } else {
          this.messageService.add({ key: 'toast1', severity: 'warn', summary: 'Lỗi', detail: 'Xóa thất bại!', life: 2000 });
        }
      });
    });
  }
}
