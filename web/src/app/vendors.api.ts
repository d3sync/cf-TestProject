import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Vendor {
  id: string;
  name: string;
  address: string;
}

@Injectable({ providedIn: 'root' })
export class VendorsApi {
  private http = inject(HttpClient);
  private base = '/api/vendors';

  list(): Observable<Vendor[]> {
    return this.http.get<Vendor[]>(this.base);
  }

  create(v: Vendor): Observable<Vendor> {
    return this.http.post<Vendor>(this.base, v);
  }

  update(v: Vendor): Observable<void> {
    return this.http.put<void>(`${this.base}/${encodeURIComponent(v.id)}`, v);
  }

  remove(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${encodeURIComponent(id)}`);
  }
}
