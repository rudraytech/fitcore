import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateGymGroupRequest, GymGroupService } from '../../../core/services/gym';
import { GymGroupDto } from '../../../core/models/generated/api-models';

@Component({
  selector: 'app-gym-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './gym-list.html',
  styleUrl: './gym-list.scss',
})
export class GymList {
  private readonly gymGroupService = inject(GymGroupService);

  gymGroups: GymGroupDto[] = [];

  searchText = '';
  loading = false;
  saving = false;

  showModal = false;
  errorMessage = '';
  successMessage = '';

  form: CreateGymGroupRequest = this.emptyForm();

  ngOnInit(): void {
    this.loadGymGroups();
  }

  emptyForm(): CreateGymGroupRequest {
    return {
      name: '',
      code: '',
      description: '',
      email: '',
      phoneNumber: '',
      website: '',
      countryId: null,
      stateId: null,
      cityId: null,
      address: '',
      postalCode: ''
    };
  }

  get filteredGymGroups(): GymGroupDto[] {
    const search = this.searchText.trim().toLowerCase();

    if (!search) {
      return this.gymGroups;
    }

    return this.gymGroups.filter(group =>
      (group.name ?? '').toLowerCase().includes(search) ||
      (group.code ?? '').toLowerCase().includes(search) ||
      (group.email ?? '').toLowerCase().includes(search)
    );
  }

  loadGymGroups(): void {
    this.loading = true;
    this.errorMessage = '';

    this.gymGroupService.getGymGroups(true).subscribe({
      next: response => {
        this.gymGroups = response ?? [];
        this.loading = false;
      },
      error: error => {
        console.error('Error loading Gym Groups:', error);
        this.errorMessage = 'Unable to load Gym Groups.';
        this.loading = false;
      }
    });
  }

  openAddForm(): void {
    this.form = this.emptyForm();
    this.errorMessage = '';
    this.successMessage = '';
    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
    this.errorMessage = '';
  }

  saveGymGroup(): void {
    if (!this.form.name?.trim() || !this.form.code?.trim()) {
      this.errorMessage = 'Gym Group Name and Code are required.';
      return;
    }

    const request: CreateGymGroupRequest = {
      ...this.form,
      name: this.form.name.trim(),
      code: this.form.code.trim().toUpperCase(),
      description: this.form.description?.trim() || null,
      email: this.form.email?.trim() || null,
      phoneNumber: this.form.phoneNumber?.trim() || null,
      website: this.form.website?.trim() || null,
      address: this.form.address?.trim() || null,
      postalCode: this.form.postalCode?.trim() || null
    };

    this.saving = true;
    this.errorMessage = '';

    this.gymGroupService.createGymGroup(request).subscribe({
      next: () => {
        this.saving = false;
        this.showModal = false;
        this.successMessage = 'Gym Group created successfully.';
        this.loadGymGroups();
        this.form = this.emptyForm();
      },
      error: error => {
        console.error('Error creating Gym Group:', error);
        this.saving = false;
        this.errorMessage =
          error?.error?.message ?? 'Unable to create Gym Group.';
      }
    });
  }

  getInitial(name?: string): string {
    return name?.charAt(0)?.toUpperCase() ?? '?';
  }
}
