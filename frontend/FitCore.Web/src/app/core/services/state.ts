import { inject, Injectable } from '@angular/core';
import { State } from '../models/generated/api-models';
import { HttpClient, HttpParams } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface CreateStateRequest {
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
export class StateService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiUrl}/masters/states`;

  getStates(countryId?: string): Observable<State[]> {
    let params = new HttpParams();

    if (countryId) {
      params = params.set('countryId', countryId);
    }

    //return this.http.get<State[]>(this.apiUrl, { params });

    return this.http.get<any[]>(this.apiUrl, { params }).pipe(
    map(states =>
      states.map(state => ({
        ...state,
        countryId: state.parentId
      } as State))
    )
  );
  }

  createState(request: CreateStateRequest): Observable<State> {
    return this.http.post<State>(this.apiUrl, request);
  }

  deleteState(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
