import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProductListSummaryComponent } from './product-list-summary.component';

describe('ProductListSummaryComponent', () => {
  let component: ProductListSummaryComponent;
  let fixture: ComponentFixture<ProductListSummaryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductListSummaryComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProductListSummaryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
