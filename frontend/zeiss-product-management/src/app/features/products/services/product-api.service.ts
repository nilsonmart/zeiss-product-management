import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import {
  CreateProductRequest,
  ProductDto,
  UpdateProductRequest,
} from '../models/product.model';

@Injectable({ providedIn: 'root' })
export class ProductApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/products`;

  getAll(): Observable<ProductDto[]> {
    return this.http.get<ProductDto[]>(this.baseUrl);
  }

  getById(id: number): Observable<ProductDto> {
    return this.http.get<ProductDto>(`${this.baseUrl}/${id}`);
  }

  searchByName(name: string): Observable<ProductDto[]> {
    const params = new HttpParams().set('name', name);
    return this.http.get<ProductDto[]>(`${this.baseUrl}/search`, { params });
  }

  getByStockRange(min: number, max: number): Observable<ProductDto[]> {
    const params = new HttpParams().set('min', min).set('max', max);
    return this.http.get<ProductDto[]>(`${this.baseUrl}/stock-level`, { params });
  }

  create(request: CreateProductRequest): Observable<ProductDto> {
    return this.http.post<ProductDto>(this.baseUrl, request);
  }

  update(id: number, request: UpdateProductRequest): Observable<ProductDto> {
    return this.http.put<ProductDto>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  decrementStock(id: number, quantity: number): Observable<ProductDto> {
    return this.http.post<ProductDto>(`${this.baseUrl}/${id}/decrement-stock/${quantity}`, null);
  }

  addToStock(id: number, quantity: number): Observable<ProductDto> {
    return this.http.post<ProductDto>(`${this.baseUrl}/${id}/add-to-stock/${quantity}`, null);
  }
}
