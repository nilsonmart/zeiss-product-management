import { HttpErrorResponse, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { ProductDto } from '../models/product.model';
import { ProductApiService } from './product-api.service';

describe('ProductApiService', () => {
  let service: ProductApiService;
  let httpMock: HttpTestingController;
  const baseUrl = `${environment.apiBaseUrl}/api/products`;

  const product: ProductDto = {
    id: 1,
    name: 'ZEISS Test',
    description: 'Lens',
    price: 100,
    stock: 10,
    createdAtUtc: '2026-01-01T00:00:00Z',
    updatedAtUtc: '2026-01-01T00:00:00Z',
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(ProductApiService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('getAll should request all products', () => {
    let result: ProductDto[] | undefined;

    service.getAll().subscribe((products) => (result = products));

    const req = httpMock.expectOne(baseUrl);
    expect(req.request.method).toBe('GET');
    req.flush([product]);

    expect(result).toEqual([product]);
  });

  it('getById should request a product by id', () => {
    let result: ProductDto | undefined;

    service.getById(1).subscribe((item) => (result = item));

    const req = httpMock.expectOne(`${baseUrl}/1`);
    expect(req.request.method).toBe('GET');
    req.flush(product);

    expect(result).toEqual(product);
  });

  it('searchByName should request products with name query', () => {
    let result: ProductDto[] | undefined;

    service.searchByName('Drive').subscribe((products) => (result = products));

    const req = httpMock.expectOne(`${baseUrl}/search?name=Drive`);
    expect(req.request.method).toBe('GET');
    req.flush([product]);

    expect(result).toEqual([product]);
  });

  it('getByStockRange should request products with min and max', () => {
    let result: ProductDto[] | undefined;

    service.getByStockRange(5, 20).subscribe((products) => (result = products));

    const req = httpMock.expectOne(`${baseUrl}/stock-level?min=5&max=20`);
    expect(req.request.method).toBe('GET');
    req.flush([product]);

    expect(result).toEqual([product]);
  });

  it('create should post a new product', () => {
    const body = {
      name: 'New',
      description: 'Desc',
      price: 12.5,
      stock: 3,
    };
    let result: ProductDto | undefined;

    service.create(body).subscribe((item) => (result = item));

    const req = httpMock.expectOne(baseUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(body);
    req.flush(product);

    expect(result).toEqual(product);
  });

  it('update should put product changes', () => {
    const body = { name: 'Updated', description: null, price: 99 };
    let result: ProductDto | undefined;

    service.update(1, body).subscribe((item) => (result = item));

    const req = httpMock.expectOne(`${baseUrl}/1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(body);
    req.flush({ ...product, ...body });

    expect(result?.name).toBe('Updated');
  });

  it('delete should send delete request', () => {
    let completed = false;

    service.delete(1).subscribe(() => (completed = true));

    const req = httpMock.expectOne(`${baseUrl}/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);

    expect(completed).toBe(true);
  });

  it('decrementStock should post decrement quantity', () => {
    let result: ProductDto | undefined;

    service.decrementStock(1, 2).subscribe((item) => (result = item));

    const req = httpMock.expectOne(`${baseUrl}/1/decrement-stock/2`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toBeNull();
    req.flush({ ...product, stock: 8 });

    expect(result?.stock).toBe(8);
  });

  it('addToStock should post add quantity', () => {
    let result: ProductDto | undefined;

    service.addToStock(1, 4).subscribe((item) => (result = item));

    const req = httpMock.expectOne(`${baseUrl}/1/add-to-stock/4`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toBeNull();
    req.flush({ ...product, stock: 14 });

    expect(result?.stock).toBe(14);
  });

  it('getById should propagate HTTP 404', () => {
    let status: number | undefined;

    service.getById(999).subscribe({
      error: (err: HttpErrorResponse) => (status = err.status),
    });

    httpMock
      .expectOne(`${baseUrl}/999`)
      .flush(
        { title: 'Product not found', detail: 'The requested product does not exist.' },
        { status: 404, statusText: 'Not Found' },
      );

    expect(status).toBe(404);
  });

  it('create should propagate HTTP 400', () => {
    let status: number | undefined;

    service.create({ name: '', price: 0, stock: 0 }).subscribe({
      error: (err: HttpErrorResponse) => (status = err.status),
    });

    httpMock
      .expectOne(baseUrl)
      .flush({ title: 'Validation failed', detail: 'Name is required.' }, { status: 400, statusText: 'Bad Request' });

    expect(status).toBe(400);
  });

  it('decrementStock should propagate HTTP 409', () => {
    let status: number | undefined;

    service.decrementStock(1, 50).subscribe({
      error: (err: HttpErrorResponse) => (status = err.status),
    });

    httpMock
      .expectOne(`${baseUrl}/1/decrement-stock/50`)
      .flush(
        {
          title: 'Insufficient stock',
          detail: 'The product does not have enough stock for the requested quantity.',
        },
        { status: 409, statusText: 'Conflict' },
      );

    expect(status).toBe(409);
  });

  it('getAll should propagate communication failure', () => {
    let status: number | undefined;

    service.getAll().subscribe({
      error: (err: HttpErrorResponse) => (status = err.status),
    });

    httpMock.expectOne(baseUrl).error(new ProgressEvent('error'), { status: 0, statusText: 'Unknown Error' });

    expect(status).toBe(0);
  });
});
