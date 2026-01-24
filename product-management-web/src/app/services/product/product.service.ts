import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Product } from '@/shared';

@Injectable({
  providedIn: 'root',
})
export class ProductService {
  private readonly baseUrl: string = environment.apiBaseUrl;
  private readonly endpoint = 'api/products';
  http = inject(HttpClient);

  listProduct(category?: string | null): Observable<Product[]> {
    let params = new HttpParams();

    if (category) {
      params = params.set('category', category);
    }

    return this.http.get<Product[]>(`${this.baseUrl}/${this.endpoint}`, { params });
  }
}
