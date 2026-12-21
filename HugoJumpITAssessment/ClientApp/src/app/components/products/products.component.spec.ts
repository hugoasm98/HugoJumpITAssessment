
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { of } from 'rxjs';
import { ProductsComponent } from './products.component';
import { ProductApiService } from '../../services';
import { ProductModel } from '../../models';
import {mockProducts} from '../../testing/products/product.mock';

describe('ProductsComponent', () => {

  let component: ProductsComponent;
  let fixture: ComponentFixture<ProductsComponent>;

  let productApiMock: any;
  let modalMock: any;

  beforeEach(() => {

    productApiMock = {
      getAll: vi.fn().mockReturnValue(
        of({ products: mockProducts })
      ),
      getOne: vi.fn(),
      search: vi.fn(),
      getStockLevel: vi.fn(),
      createOne: vi.fn(),
      updateOne: vi.fn(),
      addToStock: vi.fn(),
      decrementStock: vi.fn(),
      deleteOne: vi.fn()
    };

    modalMock = {
      open: vi.fn().mockReturnValue({
        result: Promise.resolve('Save')
      })
    };

    TestBed.configureTestingModule({
      imports: [ProductsComponent],
      providers: [
        {
          provide: ProductApiService,
          useValue: productApiMock
        },
        {
          provide: NgbModal,
          useValue: modalMock
        }
      ]
    });

    fixture = TestBed.createComponent(ProductsComponent);
    component = fixture.componentInstance;
  });

  it('should load products on initialization', () => {

    fixture.detectChanges();

    expect(productApiMock.getAll).toHaveBeenCalledTimes(1);
    expect(component.products()).toEqual(mockProducts);
  });

  it('should validate the product form', () => {

    component.productInModal.name = 'Banana';
    component.productInModal.quantity = 10;

    expect(component.isProductFormValid).toBe(true);

    component.productInModal.name = '   ';

    expect(component.isProductFormValid).toBe(false);

    component.productInModal.name = 'Banana';
    component.productInModal.quantity = -1;

    expect(component.isProductFormValid).toBe(false);
  });

  it('should validate the stock form', () => {

    component.addToStock = 10;

    expect(component.isProductStorageFormValid).toBe(true);

    component.addToStock = 0;
    component.decrementStock = 5;

    expect(component.isProductStorageFormValid).toBe(true);

    component.decrementStock = 0;

    expect(component.isProductStorageFormValid).toBe(false);
  });

  it('should search products by name', () => {

    const searchResults = [mockProducts[0]];

    productApiMock.search.mockReturnValue(
      of({ products: searchResults })
    );

    component.nameSearch = 'Banana';

    component.search();

    expect(productApiMock.search).toHaveBeenCalledWith('Banana');
    expect(component.products()).toEqual(searchResults);
  });

  it('should filter products by stock level', () => {

    const filteredProducts = [mockProducts[0]];

    productApiMock.getStockLevel.mockReturnValue(
      of({ products: filteredProducts })
    );

    component.minStockSearch = 5;
    component.maxStockSearch = 15;

    component.checkStock();

    expect(productApiMock.getStockLevel).toHaveBeenCalledWith(5, 15);
    expect(component.products()).toEqual(filteredProducts);
  });

  it('should not filter products when no stock limits are provided', () => {

    component.checkStock();

    expect(productApiMock.getStockLevel).not.toHaveBeenCalled();
  });

  it('should add stock to a product', () => {

    const updatedProduct = {
      ...mockProducts[0],
      quantity: 20
    };

    productApiMock.addToStock.mockReturnValue(
      of({ product: updatedProduct })
    );

    component.products.set([...mockProducts]);
    component.productInModal = mockProducts[0];
    component.addToStock = 10;

    const modal = { dismiss: vi.fn() };

    component.saveStorage(modal);

    expect(productApiMock.addToStock)
      .toHaveBeenCalledWith(100001, 10);

    expect(component.products()[0].quantity).toBe(20);

    expect(modal.dismiss).toHaveBeenCalledWith('Save');
  });

  it('should remove a product after successful deletion', () => {

    productApiMock.deleteOne.mockReturnValue(
      of({ product: mockProducts[0] })
    );

    component.products.set([...mockProducts]);
    component.productInRemoveModal = mockProducts[0];

    const modal = { dismiss: vi.fn() };

    component.removeProductConfirm(modal);

    expect(productApiMock.deleteOne).toHaveBeenCalledWith(100001);

    expect(component.products()).toEqual([mockProducts[1]]);

    expect(modal.dismiss).toHaveBeenCalledWith('Save');
  });

  it('should decrement product stock', () => {
    const updatedProduct = {
      ...mockProducts[0],
      quantity: 5
    };

    productApiMock.decrementStock.mockReturnValue(
      of({ product: updatedProduct })
    );

    component.products.set([...mockProducts]);
    component.productInModal = mockProducts[0];
    component.decrementStock = 5;

    const modal = { dismiss: vi.fn() };

    component.saveStorage(modal);

    expect(productApiMock.decrementStock)
      .toHaveBeenCalledWith(100001, 5);

    expect(component.products()[0].quantity).toBe(5);

    expect(modal.dismiss).toHaveBeenCalledWith('Save');
  });
});
