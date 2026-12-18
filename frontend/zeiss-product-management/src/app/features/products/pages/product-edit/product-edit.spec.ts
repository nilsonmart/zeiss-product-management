import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router, convertToParamMap, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { ApiError } from '../../../../core/models/api-error.model';
import { ProductDto } from '../../models/product.model';
import { ProductApiService } from '../../services/product-api.service';
import { ProductEdit } from './product-edit';

describe('ProductEdit', () => {
  let fixture: ComponentFixture<ProductEdit>;
  let component: ProductEdit;
  let productApi: {
    getById: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
  };
  let navigateSpy: ReturnType<typeof vi.spyOn>;

  const product: ProductDto = {
    id: 55,
    name: 'Editable',
    description: 'Desc',
    price: 33,
    stock: 2,
    createdAtUtc: '2026-01-01T00:00:00Z',
    updatedAtUtc: '2026-01-01T00:00:00Z',
  };

  beforeEach(async () => {
    productApi = {
      getById: vi.fn(() => of(product)),
      update: vi.fn(() => of({ ...product, name: 'Saved' })),
    };

    await TestBed.configureTestingModule({
      imports: [ProductEdit],
      providers: [
        provideRouter([]),
        { provide: ProductApiService, useValue: productApi },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: convertToParamMap({ id: '55' }) } },
        },
      ],
    }).compileComponents();

    navigateSpy = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(ProductEdit);
    component = fixture.componentInstance;
  });

  it('should load product for editing', () => {
    fixture.detectChanges();

    expect(productApi.getById).toHaveBeenCalledWith(55);
    expect(component.product()).toEqual(product);
    expect(component.loading()).toBe(false);
  });

  it('should update and navigate back to details', () => {
    fixture.detectChanges();

    component.onUpdate({ name: 'Saved', description: 'Desc', price: 33 });

    expect(productApi.update).toHaveBeenCalledWith(55, {
      name: 'Saved',
      description: 'Desc',
      price: 33,
    });
    expect(navigateSpy).toHaveBeenCalledWith(['/products', 55]);
  });

  it('should show ApiError when update fails', () => {
    fixture.detectChanges();
    productApi.update.mockReturnValueOnce(
      throwError(() => new ApiError('Price must be greater than 0.', 400)),
    );

    component.onUpdate({ name: 'Saved', description: null, price: 0 });

    expect(component.error()).toBe('Price must be greater than 0.');
    expect(component.submitting()).toBe(false);
  });

  it('should ignore duplicate update while submitting', () => {
    fixture.detectChanges();
    component.submitting.set(true);

    component.onUpdate({ name: 'Saved', description: 'Desc', price: 33 });

    expect(productApi.update).not.toHaveBeenCalled();
  });
});
