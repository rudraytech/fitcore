import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CityService, CreateCityRequest } from '../../../core/services/city';
import { StateService } from '../../../core/services/state';
import { City, State } from '../../../core/models/generated/api-models';

@Component({
  selector: 'app-cities',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './cities.html',
  styleUrl: './cities.scss',
})
export class Cities {
  private readonly cityService = inject(CityService);
  private readonly stateService = inject(StateService);

  cities: City[] = [];
  states: State[] = [];

  isLoading = false;
  isSaving = false;
  showForm = false;
  searchText = '';

  form = {
    stateId: '',
    name: '',
    code: ''
  };

  ngOnInit(): void {
    this.loadStates();
    this.loadCities();
  }

  loadStates(): void {
    this.stateService.getStates().subscribe({
      next: states => this.states = states,
      error: error => {
        console.error('Error loading states:', error);
        alert('Unable to load states.');
      }
    });
  }

  loadCities(): void {
    this.isLoading = true;

    this.cityService.getCities().subscribe({
      next: cities => {
        this.cities = cities;
        this.isLoading = false;
      },
      error: error => {
        console.error('Error loading cities:', error);
        this.isLoading = false;
        alert('Unable to load cities.');
      }
    });
  }

  get filteredCities(): City[] {
    const search = this.searchText.trim().toLowerCase();

    if (!search) {
      return this.cities;
    }

    return this.cities.filter(city =>
      (city.name ?? '').toLowerCase().includes(search) ||
      // (city.code ?? '').toLowerCase().includes(search) ||
      this.getStateName(city.stateId).toLowerCase().includes(search)
    );
  }

  getStateName(stateId?: string): string {
    return this.states.find(state => state.id === stateId)?.name ?? '-';
  }

  openAddForm(): void {
    this.form = {
      stateId: '',
      name: '',
      code: ''
    };

    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
  }

  saveCity(): void {
    if (!this.form.stateId || !this.form.name.trim() || !this.form.code.trim()) {
      alert('Please select a state and enter city name and code.');
      return;
    }

    const request: CreateCityRequest = {
      type: 2, // LocationMasterType.City
      name: this.form.name.trim(),
      parentId: this.form.stateId,
      code: this.form.code.trim().toUpperCase(),
      iso2Code: null,
      iso3Code: null,
      phoneCode: null
    };

    this.isSaving = true;

    this.cityService.createCity(request).subscribe({
      next: () => {
        this.isSaving = false;
        this.showForm = false;
        this.loadCities();
      },
      error: error => {
        this.isSaving = false;
        console.error('Error creating city:', error);
        alert(error?.error?.message ?? 'Unable to create city.');
      }
    });
  }

  deleteCity(city: City): void {
    if (!city.id) {
      return;
    }

    if (!confirm(`Are you sure you want to delete ${city.name ?? 'this city'}?`)) {
      return;
    }

    this.cityService.deleteCity(city.id).subscribe({
      next: () => this.loadCities(),
      error: error => {
        console.error('Error deleting city:', error);
        alert(error?.error?.message ?? 'Unable to delete city.');
      }
    });
  }
}
