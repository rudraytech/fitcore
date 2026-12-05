import { Component, inject, OnInit } from '@angular/core';
import { Country } from '../../../core/models/generated/api-models';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CountryService } from '../../../core/services/country';

@Component({
  selector: 'app-countries',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './countries.html',
  styleUrl: './countries.scss',
})
export class Countries implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly countryService = inject(CountryService);

  countries: Country[] = [];
  filteredCountries: Country[] = [];

  loading = false;
  saving = false;
  showForm = false;

  searchText = '';
  errorMessage = '';
  successMessage = '';

  countryForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    iso2Code: ['', [
      Validators.required,
      Validators.pattern(/^[A-Za-z]{2}$/)
    ]],
    iso3Code: ['', [
      Validators.required,
      Validators.pattern(/^[A-Za-z]{3}$/)
    ]],
    phoneCode: ['', [Validators.required, Validators.maxLength(10)]]
  });

  ngOnInit(): void {
    this.loadCountries();
  }

  loadCountries(): void {
    this.loading = true;
    this.errorMessage = '';

    this.countryService.getCountries().subscribe({
      next: (response) => {
        this.countries = response ?? [];
        this.applySearch();
        this.loading = false;
      },
      error: (error) => {
        this.errorMessage =
          error?.error?.message || 'Unable to load countries.';
        this.loading = false;
      }
    });
  }

  openAddForm(): void {
    this.countryForm.reset({
      name: '',
      iso2Code: '',
      iso3Code: '',
      phoneCode: ''
    });

    this.errorMessage = '';
    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
  }

  saveCountry(): void {
    if (this.countryForm.invalid) {
      this.countryForm.markAllAsTouched();
      return;
    }

    const formValue = this.countryForm.getRawValue();

    const country = new Country({
      name: formValue.name.trim(),
      iso2Code: formValue.iso2Code.trim().toUpperCase(),
      iso3Code: formValue.iso3Code.trim().toUpperCase(),
      phoneCode: formValue.phoneCode.trim(),
      isActive: true
    });

    this.saving = true;
    this.errorMessage = '';

    this.countryService.createCountry(country).subscribe({
      next: () => {
        this.saving = false;
        this.showForm = false;
        this.successMessage = 'Country added successfully.';

        this.loadCountries();
      },
      error: (error) => {
        this.saving = false;
        this.errorMessage =
          error?.error?.message || 'Unable to save country.';
      }
    });
  }

  onSearch(value: string): void {
    this.searchText = value;
    this.applySearch();
  }

  applySearch(): void {
    const search = this.searchText.toLowerCase().trim();

    this.filteredCountries = this.countries.filter(country =>
      (country.name ?? '').toLowerCase().includes(search) ||
      (country.iso2Code ?? '').toLowerCase().includes(search) ||
      (country.iso3Code ?? '').toLowerCase().includes(search) ||
      (country.phoneCode ?? '').toLowerCase().includes(search)
    );
  }

  deleteCountry(country: Country): void {
    if (!country.id) {
      return;
    }

    if (!confirm(`Are you sure you want to delete ${country.name}?`)) {
      return;
    }

    this.countryService.deleteCountry(country.id).subscribe({
      next: () => {
        this.successMessage = 'Country deleted successfully.';
        this.loadCountries();
      },
      error: (error) => {
        this.errorMessage =
          error?.error?.message || 'Unable to delete country.';
      }
    });
  }
}
