import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router, convertToParamMap, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { ApiError } from '../../../../core/models/api-error.model';
import { ProductDto } from '../../models/product.model';
import { ProductApiService } from '../../services/product-api.service';
import { ProductDetail } from './product-detail';

describe('ProductDetail', () => {
  let fixture: ComponentFixture<ProductDetail>;
  let component: ProductDetail;
  let productApi: {
    getById: ReturnType<typeof vi.fn>;
    addToStock: ReturnType<typeof vi.fn>;
    decrementStock: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };
  let navigateSpy: ReturnType<typeof vi.spyOn>;

  const product: ProductDto = {
    id: 42,
    name: 'ZEISS Detail',
    description: 'Lens',
    price: 20,
    stock: 8,
    createdAtUtc: '2026-01-01T00:00:00Z',
    updatedAtUtc: '2026-01-01T00:00:00Z',
  };

  beforeEach(async () => {
    productApi = {
      getById: vi.fn(() => of(product)),
      addToStock: vi.fn(() => of({ ...product, stock: 9 })),
      decrementStock: vi.fn(() => of({ ...product, stock: 7 })),
      delete: vi.fn(() => of(void 0)),
    };

    await TestBed.configureTestingModule({
      imports: [ProductDetail],
      providers: [
        provideRouter([]),
        { provide: ProductApiService, useValue: productApi },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: convertToParamMap({ id: '42' }) } },
        },
      ],
    }).compileComponents();

    navigateSpy = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(ProductDetail);
    component = fixture.componentInstance;
  });

  it('should load product details', () => {
    fixture.detectChanges();

    expect(productApi.getById).toHaveBeenCalledWith(42);
    expect(component.product()).toEqual(product);
    expect(component.loading()).toBe(false);
  });

  it('should show 404 ApiError message', () => {
    productApi.getById.mockReturnValueOnce(
      throwError(() => new ApiError('The requested product does not exist.', 404)),
    );

    fixture.detectChanges();

    expect(component.error()).toBe('The requested product does not exist.');
    expect(component.product()).toBeNull();
  });

  it('should add and decrement stock and refresh product', () => {
    fixture.detectChanges();

    component.onAddStock(1);
    expect(productApi.addToStock).toHaveBeenCalledWith(42, 1);
    expect(component.product()?.stock).toBe(9);
    expect(component.success()).toBe('Stock increased successfully.');

    component.onDecrementStock(2);
    expect(productApi.decrementStock).toHaveBeenCalledWith(42, 2);
    expect(component.product()?.stock).toBe(7);
    expect(component.success()).toBe('Stock decreased successfully.');
  });

  it('should ignore duplicate stock requests while busy', () => {
    fixture.detectChanges();
    component.stockBusy.set(true);

    component.onAddStock(1);

    expect(productApi.addToStock).not.toHaveBeenCalled();
  });

  it('should surface 409 stock conflict errors', () => {
    fixture.detectChanges();
    productApi.decrementStock.mockReturnValueOnce(
      throwError(
        () =>
          new ApiError('The product does not have enough stock for the requested quantity.', 409),
      ),
    );

    component.onDecrementStock(100);

    expect(component.error()).toContain('enough stock');
    expect(component.stockBusy()).toBe(false);
  });

  it('should not delete when confirmation is cancelled', () => {
    fixture.detectChanges();
    vi.spyOn(window, 'confirm').mockReturnValue(false);

    component.onDelete();

    expect(productApi.delete).not.toHaveBeenCalled();
  });

  it('should delete and navigate when confirmed', () => {
    fixture.detectChanges();
    vi.spyOn(window, 'confirm').mockReturnValue(true);

    component.onDelete();

    expect(productApi.delete).toHaveBeenCalledWith(42);
    expect(navigateSpy).toHaveBeenCalledWith(['/products']);
  });
});
