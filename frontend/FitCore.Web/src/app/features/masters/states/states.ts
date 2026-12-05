import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CountryService } from '../../../core/services/country';
import { StateService } from '../../../core/services/state';
import { Country, State } from '../../../core/models/generated/api-models';

@Component({
  selector: 'app-states',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './states.html',
  styleUrl: './states.scss',
})
export class States implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly countryService = inject(CountryService);
  private readonly stateService = inject(StateService);

  countries: Country[] = [];
  states: State[] = [];
  filteredStates: State[] = [];

  loading = false;
  saving = false;
  showForm = false;

  searchText = '';
  errorMessage = '';
  successMessage = '';

  stateForm = this.fb.nonNullable.group({
    countryId: ['', Validators.required],
    name: ['', [Validators.required, Validators.maxLength(100)]],
    code: ['', [Validators.required, Validators.maxLength(10)]]
  });

  ngOnInit(): void {
    this.loadCountries();
    this.loadStates();
  }

  loadCountries(): void {
    this.countryService.getCountries().subscribe({
      next: response => {
        this.countries = response ?? [];
      },
      error: () => {
        this.errorMessage = 'Unable to load countries.';
      }
    });
  }

  loadStates(): void {
    this.loading = true;
    this.errorMessage = '';

    this.stateService.getStates().subscribe({
      next: response => {
        this.states = response ?? [];
        this.applySearch();
        this.loading = false;
        console.log(this.states);
      },
      error: error => {
        this.errorMessage =
          error?.error?.message || 'Unable to load states.';
        this.loading = false;
      }
    });
  }

  openAddForm(): void {
    this.stateForm.reset({
      countryId: '',
      name: '',
      code: ''
    });

    this.errorMessage = '';
    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
  }

  saveState(): void {
    if (this.stateForm.invalid) {
      this.stateForm.markAllAsTouched();
      return;
    }

    const value = this.stateForm.getRawValue();

    const request = {
      type: 1,
      name: value.name.trim(),
      parentId: value.countryId,
      code: value.code.trim().toUpperCase(),
      iso2Code: null,
      iso3Code: null,
      phoneCode: null
    };

    this.saving = true;
    this.errorMessage = '';

    this.stateService.createState(request).subscribe({
      next: () => {
        this.saving = false;
        this.showForm = false;
        this.successMessage = 'State added successfully.';
        this.loadStates();
      },
      error: error => {
        this.saving = false;
        this.errorMessage =
          error?.error?.message || 'Unable to save state.';
      }
    });
  }

  onSearch(value: string): void {
    this.searchText = value;
    this.applySearch();
  }

  applySearch(): void {
    const search = this.searchText.toLowerCase().trim();

    this.filteredStates = this.states.filter(state =>
      (state.name ?? '').toLowerCase().includes(search) ||
      (state.code ?? '').toLowerCase().includes(search)
    );
  }

  getCountryName(countryId?: string): string {
    if (!countryId) {
      return '-';
    }

    return this.countries.find(c => c.id === countryId)?.name ?? '-';
  }

  deleteState(state: State): void {
    if (!state.id) {
      return;
    }

    if (!confirm(`Are you sure you want to delete ${state.name ?? 'this state'}?`)) {
      return;
    }

    this.stateService.deleteState(state.id).subscribe({
      next: () => {
        this.successMessage = 'State deleted successfully.';
        this.loadStates();
      },
      error: error => {
        this.errorMessage =
          error?.error?.message || 'Unable to delete state.';
      }
    });
  }
}
