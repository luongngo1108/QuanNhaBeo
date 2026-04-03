import { AfterViewInit, Component, Inject, OnDestroy, OnInit } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { RxFormBuilder } from '@rxweb/reactive-form-validators';
import { MessageService } from 'primeng/api';
import { Subject, take, takeUntil } from 'rxjs';
import { ConfirmModalComponent } from 'src/app/modules/shared/components/confirm-modal/confirm-modal.component';
import { TblActionType } from 'src/app/modules/shared/enum/tbl-action-type.enum';
import { BranchModel } from 'src/app/modules/shared/models/branch.model';
import { BranchManagementService } from 'src/app/modules/shared/services/branch-management.service';

@Component({
  selector: 'app-add-edit-branch',
  templateUrl: './add-edit-branch.component.html',
  styleUrls: ['./add-edit-branch.component.scss']
})
export class AddEditBranchComponent implements OnInit, OnDestroy, AfterViewInit {
  private destroy$ = new Subject<void>();
  action: TblActionType;
  branchModel: BranchModel;
  form: FormGroup;
  isLoading = false;
  isChange = false;

  constructor(
    public dialModalRef: MatDialogRef<AddEditBranchComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private branchService: BranchManagementService,
    private frmBuilder: RxFormBuilder,
    private dialog: MatDialog,
    private messageService: MessageService
  ) {
    this.action = data?.action ?? TblActionType.Add;
    this.branchModel = data?.model ?? new BranchModel();
  }

  ngOnInit(): void {
    this.form = this.frmBuilder.formGroup(BranchModel, this.branchModel);
    this.dialModalRef.updatePosition({ right: '0' });
  }

  ngAfterViewInit(): void {
    if (this.form) this.form.valueChanges.pipe(take(1)).subscribe(() => this.isChange = true);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  saveData() {
    if (!this.form.valid) return;
    this.isLoading = true;
    const model: BranchModel = Object.assign({}, this.form.value);
    this.branchService.saveBranch(model).pipe(takeUntil(this.destroy$)).subscribe(resp => {
      if (resp.result) {
        this.messageService.add({ key: 'toast1', severity: 'success', summary: 'Thành công', detail: 'Lưu chi nhánh thành công!', life: 2000 });
        this.dialModalRef.close(resp.result);
      } else {
        this.messageService.add({ key: 'toast1', severity: 'error', summary: 'Lỗi', detail: resp.message, life: 3000 });
      }
    }).add(() => this.isLoading = false);
  }

  closeDialog() {
    if (this.isChange) {
      this.isChange = false;
      const ref = this.dialog.open(ConfirmModalComponent, {
        backdropClass: 'custom-backdrop', hasBackdrop: true,
        data: { message: 'Bạn có muốn đóng? Dữ liệu chưa lưu sẽ bị mất.' }
      });
      ref.afterClosed().subscribe(res => { if (res) this.dialModalRef.close(); else this.isChange = true; });
      return;
    }
    this.dialModalRef.close(false);
  }
}
