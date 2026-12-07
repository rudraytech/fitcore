import { CommonModule } from '@angular/common';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { BranchService, CreateBranchRequest } from '../../../core/services/branch';
import { BranchDto, GymGroupDto } from '../../../core/models/generated/api-models';
import { environment } from '../../../../environments/environment';

interface LocationOption {
  id: string;
  name: string;
  parentId?: string;
}

@Component({
  selector: 'app-branch-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './branch-list.html',
  styleUrl: './branch-list.scss',
})
export class BranchList implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly branchService = inject(BranchService);

  private readonly baseUrl = `${environment.apiUrl}`;

  branches: BranchDto[] = [];
  gymGroups: GymGroupDto[] = [];

  countries: LocationOption[] = [];
  states: LocationOption[] = [];
  cities: LocationOption[] = [];
  postalCodes: LocationOption[] = [];

  searchText = '';
  loading = false;
  saving = false;
  showModal = false;

  errorMessage = '';
  successMessage = '';

  form: CreateBranchRequest = this.emptyForm();

  ngOnInit(): void {
    this.loadBranches();
    this.loadGymGroups();
    this.loadCountries();
  }

  private emptyForm(): CreateBranchRequest {
    return {
      gymId: '',
      name: '',
      code: '',
      description: null,
      email: null,
      phoneNumber: null,
      countryId: null,
      stateId: null,
      cityId: null,
      address: null,
      postalCodeId: null
    };
  }

  get filteredBranches(): BranchDto[] {
    const search = this.searchText.trim().toLowerCase();

    if (!search) return this.branches;

    return this.branches.filter(branch =>
      (branch.name ?? '').toLowerCase().includes(search) ||
      (branch.code ?? '').toLowerCase().includes(search) ||
      (branch.email ?? '').toLowerCase().includes(search)
    );
  }

  get activeCount(): number {
    return this.branches.filter(x => x.isActive === true).length;
  }

  get inactiveCount(): number {
    return this.branches.filter(x => x.isActive === false).length;
  }

  loadBranches(): void {
    this.loading = true;

    this.branchService.getBranches(true).subscribe({
      next: result => {
        this.branches = result ?? [];
        this.loading = false;
      },
      error: error => {
        console.error('Unable to load branches:', error);
        this.errorMessage = 'Unable to load branches. Check the API endpoint.';
        this.loading = false;
      }
    });
  }

  loadGymGroups(): void {
    this.http.get<GymGroupDto[]>(
      `${this.baseUrl}/gym-groups?includeInactive=false`
    ).subscribe({
      next: result => this.gymGroups = result ?? [],
      error: error => console.error('Unable to load parent records:', error)
    });
    console.log(this.gymGroups);
  }

  loadCountries(): void {
    this.http.get<any[]>(`${this.baseUrl}/masters/countries`).subscribe({
      next: result => {
        this.countries = (result ?? []).map(x => ({
          id: x.id,
          name: x.name
        }));
      },
      error: error => console.error('Unable to load countries:', error)
    });
  }

  onCountryChange(): void {
    this.form.stateId = null;
    this.form.cityId = null;
    this.form.postalCodeId = null;

    this.states = [];
    this.cities = [];
    this.postalCodes = [];

    if (!this.form.countryId) return;

    const params = new HttpParams().set('countryId', this.form.countryId);

    this.http.get<any[]>(`${this.baseUrl}/masters/states`, { params })
      .subscribe({
        next: result => {
          this.states = (result ?? []).map(x => ({
            id: x.id,
            name: x.name,
            parentId: x.parentId
          }));
        },
        error: error => console.error('Unable to load states:', error)
      });
  }

  onStateChange(): void {
    this.form.cityId = null;
    this.form.postalCodeId = null;

    this.cities = [];
    this.postalCodes = [];

    if (!this.form.stateId) return;

    const params = new HttpParams().set('stateId', this.form.stateId);

    this.http.get<any[]>(`${this.baseUrl}/masters/cities`, { params })
      .subscribe({
        next: result => {
          this.cities = (result ?? []).map(x => ({
            id: x.id,
            name: x.name,
            parentId: x.parentId
          }));
        },
        error: error => console.error('Unable to load cities:', error)
      });
  }

  onCityChange(): void {
    this.form.postalCodeId = null;
    this.postalCodes = [];

    if (!this.form.cityId) return;

    const params = new HttpParams().set('cityId', this.form.cityId);

    this.http.get<any[]>(`${this.baseUrl}/masters/postal-codes`, { params })
      .subscribe({
        next: result => {
          this.postalCodes = (result ?? []).map(x => ({
            id: x.id,
            name: x.name
          }));
        },
        error: error => console.error('Unable to load postal codes:', error)
      });
  }

  openAddForm(): void {
    this.form = this.emptyForm();
    this.states = [];
    this.cities = [];
    this.postalCodes = [];
    this.errorMessage = '';
    this.showModal = true;
  }

  closeModal(): void {
    if (this.saving) return;
    this.showModal = false;
    this.errorMessage = '';
  }

  saveBranch(): void {
    if (!this.form.gymId || !this.form.name.trim() || !this.form.code.trim()) {
      this.errorMessage = 'Parent Gym, Branch Name and Code are required.';
      return;
    }

    const request: CreateBranchRequest = {
      ...this.form,
      name: this.form.name.trim(),
      code: this.form.code.trim().toUpperCase(),
      description: this.form.description?.trim() || null,
      email: this.form.email?.trim() || null,
      phoneNumber: this.form.phoneNumber?.trim() || null,
      address: this.form.address?.trim() || null
    };

    this.saving = true;
    this.errorMessage = '';

    this.branchService.createBranch(request).subscribe({
      next: () => {
        this.saving = false;
        this.showModal = false;
        this.successMessage = 'Branch created successfully.';
        this.form = this.emptyForm();
        this.loadBranches();
      },
      error: error => {
        console.error('Unable to create branch:', error);
        this.saving = false;
        this.errorMessage =
          error?.error?.message ??
          error?.error?.title ??
          'Unable to create branch.';
      }
    });
  }

  getInitial(name?: string): string {
    return name?.charAt(0)?.toUpperCase() || '?';
  }

  getParentName(gymId?: string): string {
    return this.gymGroups.find(x => x.id === gymId)?.name ?? '-';
  }
}
