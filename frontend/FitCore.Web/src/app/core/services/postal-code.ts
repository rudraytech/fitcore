import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import{environment} from '../../../environments/environment'
import { map, Observable } from 'rxjs';
import { PostalCode } from '../models/generated/api-models';

export interface CreatePostalCodeRequest {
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
export class PostalCodeService  {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/masters/postal-codes`;

  getPostalCodes(cityId?: string): Observable<PostalCode[]> {
    let params = new HttpParams();

    if (cityId) {
      params = params.set('cityId', cityId);
    }

    return this.http.get<any[]>(this.apiUrl, { params }).pipe(
      map(postalCodes =>
        postalCodes.map(postalCode => ({
          ...postalCode,
          cityId: postalCode.parentId
        } as PostalCode))
      )
    );
  }

  createPostalCode(request: CreatePostalCodeRequest): Observable<PostalCode> {
    return this.http.post<PostalCode>(this.apiUrl, request);
  }

  deletePostalCode(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
