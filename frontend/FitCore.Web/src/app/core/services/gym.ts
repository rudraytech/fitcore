import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { GymGroupDto } from '../models/generated/api-models';

export interface CreateGymGroupRequest {
  name: string;
  code: string;
  description?: string | null;
  email?: string | null;
  phoneNumber?: string | null;
  website?: string | null;
  countryId?: string | null;
  stateId?: string | null;
  cityId?: string | null;
  address?: string | null;
  postalCode?: string | null;
}

@Injectable({
  providedIn: 'root',
})
export class GymGroupService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiUrl}/gym-groups`;

  getGymGroups(includeInactive = true): Observable<GymGroupDto[]> {
    const params = new HttpParams()
      .set('includeInactive', includeInactive);

    return this.http.get<GymGroupDto[]>(this.apiUrl, { params });
  }

  createGymGroup(
    request: CreateGymGroupRequest
  ): Observable<GymGroupDto> {
    return this.http.post<GymGroupDto>(this.apiUrl, request);
  }
}
