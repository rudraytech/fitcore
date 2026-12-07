import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { City } from '../models/generated/api-models';
import { environment } from '../../../environments/environment';

export interface CreateCityRequest {
  type: number;
  name: string;
  parentId: string;
  code: string;
  iso2Code: string | null;
  iso3Code: string | null;
  phoneCode: string | null;
}

@Injectable({
  providedIn: 'root',
})
export class CityService {
  private readonly _http = inject(HttpClient);
  public get http() {
    return this._http;
  }
  private readonly apiUrl = `${environment.apiUrl}/masters/cities`;

  getCities(stateId?: string): Observable<City[]> {
    let params = new HttpParams();
    console.log('Cities API URL:', this.apiUrl);

    if (stateId) {
      params = params.set('stateId', stateId);
    }

    return this.http.get<any[]>(this.apiUrl, { params }).pipe(
      map(cities =>
        cities.map(city => ({
          ...city,
          stateId: city.parentId
        } as City))
      )
    );
  }

  createCity(request: CreateCityRequest): Observable<City> {
    return this.http.post<City>(this.apiUrl, request);
  }

  deleteCity(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
