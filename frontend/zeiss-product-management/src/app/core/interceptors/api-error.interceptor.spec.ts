import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { throwError } from 'rxjs';
import { ApiError } from '../models/api-error.model';
import { apiErrorInterceptor } from './api-error.interceptor';

describe('apiErrorInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([apiErrorInterceptor])),
        provideHttpClientTesting(),
      ],
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('maps HTTP 400 validation detail to ApiError', () => {
    let error: ApiError | undefined;

    http.get('/api/products').subscribe({
      error: (err: unknown) => (error = err as ApiError),
    });

    httpMock.expectOne('/api/products').flush(
      { title: 'Validation failed', detail: 'Name is required.', status: 400 },
      { status: 400, statusText: 'Bad Request' },
    );

    expect(error).toBeInstanceOf(ApiError);
    expect(error?.status).toBe(400);
    expect(error?.message).toBe('Name is required.');
  });

  it('maps HTTP 404 problem details to ApiError', () => {
    let error: ApiError | undefined;

    http.get('/api/products/999').subscribe({
      error: (err: unknown) => (error = err as ApiError),
    });

    httpMock.expectOne('/api/products/999').flush(
      {
        title: 'Product not found',
        detail: 'The requested product does not exist.',
        status: 404,
      },
      { status: 404, statusText: 'Not Found' },
    );

    expect(error?.status).toBe(404);
    expect(error?.message).toBe('The requested product does not exist.');
  });

  it('maps HTTP 409 stock conflict to ApiError', () => {
    let error: ApiError | undefined;

    http.post('/api/products/1/decrement-stock/50', null).subscribe({
      error: (err: unknown) => (error = err as ApiError),
    });

    httpMock.expectOne('/api/products/1/decrement-stock/50').flush(
      {
        title: 'Insufficient stock',
        detail: 'The product does not have enough stock for the requested quantity.',
        status: 409,
      },
      { status: 409, statusText: 'Conflict' },
    );

    expect(error?.status).toBe(409);
    expect(error?.message).toContain('enough stock');
  });

  it('maps communication failure (status 0) to ApiError', () => {
    let error: ApiError | undefined;

    http.get('/api/products').subscribe({
      error: (err: unknown) => (error = err as ApiError),
    });

    httpMock.expectOne('/api/products').error(new ProgressEvent('error'), {
      status: 0,
      statusText: 'Unknown Error',
    });

    expect(error).toBeInstanceOf(ApiError);
    expect(error?.status).toBe(0);
    expect(error?.message).toContain('Unable to reach the API');
  });

  it('prefers validation errors collection when present', () => {
    let error: ApiError | undefined;

    http.post('/api/products', {}).subscribe({
      error: (err: unknown) => (error = err as ApiError),
    });

    httpMock.expectOne('/api/products').flush(
      {
        title: 'One or more validation errors occurred.',
        status: 400,
        errors: {
          Name: ['The Name field is required.'],
          Price: ['Price must be greater than 0.'],
        },
      },
      { status: 400, statusText: 'Bad Request' },
    );

    expect(error?.message).toContain('The Name field is required.');
    expect(error?.message).toContain('Price must be greater than 0.');
  });

  it('rethrows non-HttpErrorResponse errors unchanged', () => {
    const original = new Error('boom');
    let caught: unknown;

    apiErrorInterceptor({} as never, () => throwError(() => original)).subscribe({
      error: (err: unknown) => (caught = err),
    });

    expect(caught).toBe(original);
  });
});
