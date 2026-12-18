import { ComponentFixture, TestBed } from '@angular/core/testing';
import { StockActions } from './stock-actions';

describe('StockActions', () => {
  let fixture: ComponentFixture<StockActions>;
  let component: StockActions;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockActions],
    }).compileComponents();

    fixture = TestBed.createComponent(StockActions);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should not emit when quantity is invalid', () => {
    const addSpy = vi.fn();
    const decSpy = vi.fn();
    component.addRequested.subscribe(addSpy);
    component.decrementRequested.subscribe(decSpy);
    component.form.setValue({ quantity: 0 });

    component.onAdd();
    component.onDecrement();

    expect(addSpy).not.toHaveBeenCalled();
    expect(decSpy).not.toHaveBeenCalled();
  });

  it('should emit add and decrement quantities', () => {
    const addSpy = vi.fn();
    const decSpy = vi.fn();
    component.addRequested.subscribe(addSpy);
    component.decrementRequested.subscribe(decSpy);
    component.form.setValue({ quantity: 3 });

    component.onAdd();
    component.onDecrement();

    expect(addSpy).toHaveBeenCalledWith(3);
    expect(decSpy).toHaveBeenCalledWith(3);
  });

  it('should not emit while busy', () => {
    const addSpy = vi.fn();
    component.addRequested.subscribe(addSpy);
    fixture.componentRef.setInput('busy', true);
    fixture.detectChanges();
    component.form.setValue({ quantity: 2 });

    component.onAdd();

    expect(addSpy).not.toHaveBeenCalled();
  });
});
