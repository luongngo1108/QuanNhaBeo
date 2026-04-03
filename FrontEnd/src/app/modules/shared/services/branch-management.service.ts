import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/enviroments/enviroment';
import { BranchModel } from '../models/branch.model';
import { ReturnResult } from '../models/return-result';

@Injectable({ providedIn: 'root' })
export class BranchManagementService {
  baseUrl = environment.apiBranchManagement;

  constructor(private http: HttpClient) {}

  getAllBranches(): Observable<ReturnResult<BranchModel[]>> {
    return this.http.get<ReturnResult<BranchModel[]>>(`${this.baseUrl}/all-branches`);
  }

  saveBranch(model: BranchModel): Observable<ReturnResult<BranchModel>> {
    return this.http.post<ReturnResult<BranchModel>>(`${this.baseUrl}/save-branch`, model);
  }

  deleteBranches(ids: string[]): Observable<ReturnResult<boolean>> {
    return this.http.post<ReturnResult<boolean>>(`${this.baseUrl}/delete-branches`, ids);
  }
}
