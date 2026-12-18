import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { ApiError } from '../../../../core/models/api-error.model';
import { ProductApiService } from '../../services/product-api.service';
import { ProductCreate } from './product-create';

describe('ProductCreate', () => {
  let fixture: ComponentFixture<ProductCreate>;
  let component: ProductCreate;
  let productApi: { create: ReturnType<typeof vi.fn> };
  let navigateSpy: ReturnType<typeof vi.spyOn>;

  beforeEach(async () => {
    productApi = {
      create: vi.fn(() =>
        of({
          id: 77,
          name: 'Created',
          description: null,
          price: 1,
          stock: 1,
          createdAtUtc: '2026-01-01T00:00:00Z',
          updatedAtUtc: '2026-01-01T00:00:00Z',
        }),
      ),
    };

    await TestBed.configureTestingModule({
      imports: [ProductCreate],
      providers: [provideRouter([]), { provide: ProductApiService, useValue: productApi }],
    }).compileComponents();

    const router = TestBed.inject(Router);
    navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    fixture = TestBed.createComponent(ProductCreate);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create product and navigate to details', () => {
    component.onCreate({ name: 'Created', description: null, price: 1, stock: 1 });

    expect(productApi.create).toHaveBeenCalled();
    expect(navigateSpy).toHaveBeenCalledWith(['/products', 77]);
    expect(component.submitting()).toBe(false);
  });

  it('should show validation ApiError on create failure', () => {
    productApi.create.mockReturnValueOnce(
      throwError(() => new ApiError('Name is required.', 400)),
    );

    component.onCreate({ name: '', price: 1, stock: 1 });

    expect(component.error()).toBe('Name is required.');
    expect(component.submitting()).toBe(false);
  });

  it('should ignore duplicate create while submitting', () => {
    component.submitting.set(true);

    component.onCreate({ name: 'Created', description: null, price: 1, stock: 1 });

    expect(productApi.create).not.toHaveBeenCalled();
  });
});
