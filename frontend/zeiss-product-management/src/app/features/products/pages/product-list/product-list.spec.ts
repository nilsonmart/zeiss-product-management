import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { ApiError } from '../../../../core/models/api-error.model';
import { ProductDto } from '../../models/product.model';
import { ProductApiService } from '../../services/product-api.service';
import { ProductList } from './product-list';

describe('ProductList', () => {
  let fixture: ComponentFixture<ProductList>;
  let component: ProductList;
  let productApi: {
    getAll: ReturnType<typeof vi.fn>;
    searchByName: ReturnType<typeof vi.fn>;
    getByStockRange: ReturnType<typeof vi.fn>;
  };

  const products: ProductDto[] = [
    {
      id: 1,
      name: 'ZEISS A',
      description: null,
      price: 10,
      stock: 5,
      createdAtUtc: '2026-01-01T00:00:00Z',
      updatedAtUtc: '2026-01-01T00:00:00Z',
    },
  ];

  beforeEach(async () => {
    productApi = {
      getAll: vi.fn(() => of(products)),
      searchByName: vi.fn(() => of(products)),
      getByStockRange: vi.fn(() => of(products)),
    };

    await TestBed.configureTestingModule({
      imports: [ProductList],
      providers: [provideRouter([]), { provide: ProductApiService, useValue: productApi }],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductList);
    component = fixture.componentInstance;
  });

  it('should load all products on init', () => {
    fixture.detectChanges();

    expect(productApi.getAll).toHaveBeenCalled();
    expect(component.products()).toEqual(products);
    expect(component.loading()).toBe(false);
    expect(component.activeFilter()).toBe('All products');
  });

  it('should search by name', () => {
    fixture.detectChanges();
    component.onSearch({ name: 'Drive' });

    expect(productApi.searchByName).toHaveBeenCalledWith('Drive');
    expect(component.activeFilter()).toBe('Search: "Drive"');
  });

  it('should filter by stock range', () => {
    fixture.detectChanges();
    component.onStockFilter({ min: 1, max: 10 });

    expect(productApi.getByStockRange).toHaveBeenCalledWith(1, 10);
    expect(component.activeFilter()).toBe('Stock between 1 and 10');
  });

  it('should show ApiError message when loading fails', () => {
    productApi.getAll.mockReturnValueOnce(
      throwError(() => new ApiError('Unable to reach the API', 0)),
    );

    fixture.detectChanges();

    expect(component.error()).toBe('Unable to reach the API');
    expect(component.products()).toEqual([]);
    expect(component.loading()).toBe(false);
  });

  it('should not render empty state when loading failed', () => {
    productApi.getAll.mockReturnValueOnce(
      throwError(() => new ApiError('Unable to reach the API', 0)),
    );

    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.empty')).toBeNull();
    expect(compiled.textContent).toContain('Unable to reach the API');
  });
});
