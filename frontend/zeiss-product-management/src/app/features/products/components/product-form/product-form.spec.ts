import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductDto } from '../../models/product.model';
import { ProductForm } from './product-form';

describe('ProductForm', () => {
  let fixture: ComponentFixture<ProductForm>;
  let component: ProductForm;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductForm],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductForm);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should not emit when create form is invalid', () => {
    const spy = vi.fn();
    component.createSubmitted.subscribe(spy);

    component.onSubmit();

    expect(component.form.invalid).toBe(true);
    expect(spy).not.toHaveBeenCalled();
  });

  it('should not emit when name is only whitespace', () => {
    const spy = vi.fn();
    component.createSubmitted.subscribe(spy);
    component.form.setValue({
      name: '   ',
      description: '',
      price: 10,
      stock: 1,
    });

    component.onSubmit();

    expect(component.form.controls.name.invalid).toBe(true);
    expect(spy).not.toHaveBeenCalled();
  });

  it('should not emit while submitting', () => {
    const spy = vi.fn();
    component.createSubmitted.subscribe(spy);
    fixture.componentRef.setInput('submitting', true);
    fixture.detectChanges();
    component.form.setValue({
      name: 'Valid',
      description: '',
      price: 10,
      stock: 1,
    });

    component.onSubmit();

    expect(spy).not.toHaveBeenCalled();
  });

  it('should emit create payload when valid', () => {
    const spy = vi.fn();
    component.createSubmitted.subscribe(spy);

    component.form.setValue({
      name: '  ZEISS Lens  ',
      description: '  Daily use  ',
      price: 199.99,
      stock: 4,
    });

    component.onSubmit();

    expect(spy).toHaveBeenCalledWith({
      name: 'ZEISS Lens',
      description: 'Daily use',
      price: 199.99,
      stock: 4,
    });
  });

  it('should emit update payload in edit mode', () => {
    fixture.componentRef.setInput('mode', 'edit');
    fixture.detectChanges();

    const spy = vi.fn();
    component.updateSubmitted.subscribe(spy);

    component.form.setValue({
      name: 'Updated',
      description: '',
      price: 50,
      stock: 1,
    });

    component.onSubmit();

    expect(spy).toHaveBeenCalledWith({
      name: 'Updated',
      description: null,
      price: 50,
    });
  });

  it('should patch values when product input is provided', () => {
    const product: ProductDto = {
      id: 10,
      name: 'Existing',
      description: null,
      price: 12,
      stock: 7,
      createdAtUtc: '2026-01-01T00:00:00Z',
      updatedAtUtc: '2026-01-01T00:00:00Z',
    };

    fixture.componentRef.setInput('product', product);
    fixture.detectChanges();

    expect(component.form.getRawValue()).toEqual({
      name: 'Existing',
      description: '',
      price: 12,
      stock: 7,
    });
  });
});
