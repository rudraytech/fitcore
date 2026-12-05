import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import{environment} from '../../../environments/environment'
import { Observable } from 'rxjs';
import{ Country } from '../models/generated/api-models';

@Injectable({
  providedIn: 'root',
})
export class CountryService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Masters/countries`;

  getCountries(): Observable<Country[]> {
    return this.http.get<Country[]>(this.apiUrl);
  }
  createCountry(request: Country): Observable<Country> {
    return this.http.post<Country>(this.apiUrl, request);
  }

  deleteCountry(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
