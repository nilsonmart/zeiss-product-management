import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductFilters } from './product-filters';

describe('ProductFilters', () => {
  let fixture: ComponentFixture<ProductFilters>;
  let component: ProductFilters;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductFilters],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductFilters);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should not search with empty name', () => {
    const spy = vi.fn();
    component.searchRequested.subscribe(spy);

    component.onSearch();

    expect(spy).not.toHaveBeenCalled();
  });

  it('should not search with whitespace-only name', () => {
    const spy = vi.fn();
    component.searchRequested.subscribe(spy);
    component.searchForm.setValue({ name: '   ' });

    component.onSearch();

    expect(spy).not.toHaveBeenCalled();
  });

  it('should not emit filters while disabled', () => {
    const searchSpy = vi.fn();
    const stockSpy = vi.fn();
    component.searchRequested.subscribe(searchSpy);
    component.stockFilterRequested.subscribe(stockSpy);
    fixture.componentRef.setInput('disabled', true);
    fixture.detectChanges();
    component.searchForm.setValue({ name: 'Lens' });
    component.stockForm.setValue({ min: 1, max: 10 });

    component.onSearch();
    component.onStockFilter();

    expect(searchSpy).not.toHaveBeenCalled();
    expect(stockSpy).not.toHaveBeenCalled();
  });

  it('should emit trimmed name search', () => {
    const spy = vi.fn();
    component.searchRequested.subscribe(spy);
    component.searchForm.setValue({ name: '  Blue  ' });

    component.onSearch();

    expect(spy).toHaveBeenCalledWith({ name: 'Blue' });
  });

  it('should reject stock range when min exceeds max', () => {
    const spy = vi.fn();
    component.stockFilterRequested.subscribe(spy);
    component.stockForm.setValue({ min: 20, max: 5 });

    component.onStockFilter();

    expect(component.stockForm.controls.max.errors).toEqual({ range: true });
    expect(spy).not.toHaveBeenCalled();
  });

  it('should emit stock range and reset filters', () => {
    const stockSpy = vi.fn();
    const resetSpy = vi.fn();
    component.stockFilterRequested.subscribe(stockSpy);
    component.resetRequested.subscribe(resetSpy);

    component.stockForm.setValue({ min: 1, max: 10 });
    component.onStockFilter();
    expect(stockSpy).toHaveBeenCalledWith({ min: 1, max: 10 });

    component.searchForm.setValue({ name: 'x' });
    component.onReset();

    expect(component.searchForm.controls.name.value).toBe('');
    expect(component.stockForm.getRawValue()).toEqual({ min: 0, max: 100 });
    expect(resetSpy).toHaveBeenCalled();
  });
});
