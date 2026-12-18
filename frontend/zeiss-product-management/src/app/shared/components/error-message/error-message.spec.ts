import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ErrorMessage } from './error-message';

describe('ErrorMessage', () => {
  let fixture: ComponentFixture<ErrorMessage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ErrorMessage],
    }).compileComponents();

    fixture = TestBed.createComponent(ErrorMessage);
  });

  it('should render the message and emit dismiss', () => {
    const spy = vi.fn();
    fixture.componentRef.setInput('message', 'Something failed');
    fixture.componentRef.setInput('dismissible', true);
    fixture.componentInstance.dismissed.subscribe(spy);
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Something failed');

    compiled.querySelector('button')?.click();
    expect(spy).toHaveBeenCalled();
  });
});
