import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreatePostalCodeRequest, PostalCodeService } from '../../../core/services/postal-code';
import { CityService } from '../../../core/services/city';
import { City, PostalCode } from '../../../core/models/generated/api-models';

@Component({
  selector: 'app-postal-codes',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './postal-codes.html',
  styleUrl: './postal-codes.scss',
})
export class PostalCodes implements OnInit {
  private readonly postalCodeService = inject(PostalCodeService);
  private readonly cityService = inject(CityService);

  postalCodes: PostalCode[] = [];
  cities: City[] = [];

  isLoading = false;
  isSaving = false;
  showForm = false;
  searchText = '';

  form = {
    cityId: '',
    name: '',
    code: ''
  };

  ngOnInit(): void {
    this.loadCities();
    this.loadPostalCodes();
  }

  loadCities(): void {
    this.cityService.getCities().subscribe({
      next: cities => this.cities = cities,
      error: error => {
        console.error('Error loading cities:', error);
        alert('Unable to load cities.');
      }
    });
  }

  loadPostalCodes(): void {
    this.isLoading = true;

    this.postalCodeService.getPostalCodes().subscribe({
      next: postalCodes => {
        this.postalCodes = postalCodes;
        this.isLoading = false;

        console.log(this.postalCodes);
      },
      error: error => {
        console.error('Error loading postal codes:', error);
        this.isLoading = false;
        alert('Unable to load postal codes.');
      }
    });
  }

  get filteredPostalCodes(): PostalCode[] {
    const search = this.searchText.trim().toLowerCase();

    if (!search) {
      return this.postalCodes;
    }

    return this.postalCodes.filter(postalCode =>
      (postalCode.areaName ?? '').toLowerCase().includes(search) ||
      (postalCode.code ?? '').toLowerCase().includes(search) ||
      this.getCityName(postalCode.cityId).toLowerCase().includes(search)
    );
  }

  getCityName(cityId?: string): string {
    return this.cities.find(city => city.id === cityId)?.name ?? '-';
  }

  openAddForm(): void {
    this.form = {
      cityId: '',
      name: '',
      code: ''
    };

    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
  }

  savePostalCode(): void {
    if (
      !this.form.cityId ||
      !this.form.name.trim() ||
      !this.form.code.trim()
    ) {
      alert('Please select a city and enter postal code details.');
      return;
    }

    const request: CreatePostalCodeRequest = {
      type: 3, // LocationMasterType.PostalCode
      name: this.form.name.trim(),
      parentId: this.form.cityId,
      code: this.form.code.trim(),
      iso2Code: null,
      iso3Code: null,
      phoneCode: null
    };

    this.isSaving = true;

    this.postalCodeService.createPostalCode(request).subscribe({
      next: () => {
        this.isSaving = false;
        this.showForm = false;
        this.loadPostalCodes();
      },
      error: error => {
        this.isSaving = false;
        console.error('Error creating postal code:', error);
        alert(error?.error?.message ?? 'Unable to create postal code.');
      }
    });
  }

  deletePostalCode(postalCode: PostalCode): void {
    if (!postalCode.id) {
      return;
    }

    if (!confirm(`Are you sure you want to delete ${postalCode.areaName ?? 'this postal code'}?`)) {
      return;
    }

    this.postalCodeService.deletePostalCode(postalCode.id).subscribe({
      next: () => this.loadPostalCodes(),
      error: error => {
        console.error('Error deleting postal code:', error);
        alert(error?.error?.message ?? 'Unable to delete postal code.');
      }
    });
  }
}
