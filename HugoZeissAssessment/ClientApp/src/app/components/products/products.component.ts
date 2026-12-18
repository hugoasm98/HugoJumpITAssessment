import {Component, inject, OnInit, signal, TemplateRef} from '@angular/core';
import {NgbModal} from '@ng-bootstrap/ng-bootstrap';
import {ApiResGetProductModel, ProductModel} from '../../models';
import {ToastComponent} from '../shared/toast.component';
import {ProductApiService} from '../../services';
import {FormsModule} from '@angular/forms';
import {forkJoin, Observable, of} from 'rxjs';

@Component({
  selector: 'app-products',
  styleUrl: './products.scss',
  templateUrl: './products.component.html',
  imports: [
    ToastComponent,
    FormsModule
  ]
})
export class ProductsComponent implements OnInit {
  private modalService = inject(NgbModal);
  private productApiService = inject(ProductApiService);


  products = signal<ProductModel[]>([]);
  productInRemoveModal: ProductModel = new ProductModel();
  productInModal: ProductModel = new ProductModel();

  nameSearch: string = "";
  minStockSearch?: number;
  maxStockSearch?: number;

  addToStock: number = 0;
  decrementStock: number = 0;

  get isCheckStockValid(){
    return this.minStockSearch != null || this.maxStockSearch != null;
  }

  get isProductFormValid(){
    return this.productInModal.name.trim() != "" && this.productInModal.quantity != null && this.productInModal.quantity >= 0;
  }

  get isProductStorageFormValid(){
    return this.addToStock > 0 || this.decrementStock > 0;
  }


  constructor() {
  }

  ngOnInit(): void {
    this.productApiService.getAll().subscribe(res => {
      this.products.update(products => res.products);
    })
  }

  openModal(content: TemplateRef<any>, size: string = 'lg') {
    this.modalService.open(content, {size: size, ariaLabelledBy: 'modal-basic-title' }).result.then(
      (result) => {

      },
      (reason) => {

      },
    );
  }

  updateProducts(product: ProductModel) {
    this.products.update(products =>
      products.map(item =>
        item.id === product.id ? product : item
      )
    );
  }

  openProductModal(content: TemplateRef<any>, product?: ProductModel) {
    if(product == null) {
      this.productInModal = new ProductModel();
      this.openModal(content, "xl");
    }else{
      this.productApiService.getOne(product.id).subscribe(res => {
        if(res.product) {
          this.productInModal = Object.assign(new ProductModel(), res.product);
          this.openModal(content, "xl");
        }
      })
    }
    this.productInModal = Object.assign(new ProductModel(), product);
  }

  openProductStorageModal(content: TemplateRef<any>, product?: ProductModel) {
    this.productInModal = Object.assign(new ProductModel(), product);
    this.openModal(content, "xl");
  }

  openProductInRemoveModal(content: TemplateRef<any>, product: ProductModel) {
    this.productInRemoveModal = product;
    this.openModal(content);
  }

  search(){
    this.productApiService.search(this.nameSearch).subscribe(res => {
      this.products.update(products => res.products)
    })
  }

  checkStock(){
    if(this.isCheckStockValid) {
      let minStock = this.minStockSearch as number;
      let maxStock = this.maxStockSearch as number;
      this.productApiService.getStockLevel(minStock, maxStock).subscribe(res => {
        this.products.update(products => res.products)
      })
    }
  }

  saveProduct(modal: any){
    if(this.productInModal.id == 0){
      this.productApiService.createOne(this.productInModal).subscribe(res => {
        if(res.product)
          this.products.update(products => [...products, res.product as ProductModel]);
      });
    } else {
      this.productApiService.updateOne(this.productInModal.id, this.productInModal).subscribe(res => {
        if(res.product){
          this.updateProducts(res.product);
        }
      });
    }
    modal.dismiss("Save");
  }

  saveStorage(modal: any){
    let apiCall: Observable<ApiResGetProductModel> | undefined;
    if(this.addToStock > 0)
      apiCall = this.productApiService.addToStock(this.productInModal.id, this.addToStock);
    else if(this.decrementStock > 0)
      apiCall = this.productApiService.decrementStock(this.productInModal.id, this.decrementStock);
    if(apiCall){
      apiCall.subscribe(res => {
        if(res.product)
          this.updateProducts(res.product);
      })
    }
    modal.dismiss("Save");
  }

  removeProductConfirm(modal: any){
    this.productApiService.deleteOne(this.productInRemoveModal.id).subscribe(res => {
      if(res.product){
        this.products.update(products => {
          let index = products.findIndex(item => item.id == this.productInRemoveModal.id);
          products.splice(index, 1);
          return products;
        });
      }
    });
    modal.dismiss("Save");
  }
}
