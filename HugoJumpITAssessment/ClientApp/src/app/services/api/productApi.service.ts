import {Service} from '@angular/core';
import {ApiService} from './api.service';
import {ApiResGetProductModel, ApiResGetProductsModel, ProductModel} from '../../models';

@Service()
export class ProductApiService extends ApiService {
  public getAll() {
    return this.get<ApiResGetProductsModel>(this.apiEndpoints.products.root);
  }

  public createOne(product: ProductModel) {
    return this.post<ApiResGetProductModel>(this.apiEndpoints.products.root, product);
  }

  public getOne(id: number) {
    return this.get<ApiResGetProductModel>(`${this.apiEndpoints.products.root}/${id}`);
  }

  public updateOne(id: number, product: ProductModel) {
    return this.put<ApiResGetProductModel>(`${this.apiEndpoints.products.root}/${id}`, product);
  }

  public deleteOne(id: number) {
    return this.delete<ApiResGetProductModel>(this.apiEndpoints.products.root, id);
  }

  public decrementStock(id: number, quantity: number) {
    let endpoint = `${this.formatEndpoint(this.apiEndpoints.products.decrementStock, id)}/${quantity}`
    return this.put<ApiResGetProductModel>(endpoint, null);
  }

  public addToStock(id: number, quantity: number) {
    let endpoint = `${this.formatEndpoint(this.apiEndpoints.products.addToStock, id)}/${quantity}`
    return this.put<ApiResGetProductModel>(endpoint, null);
  }

  public search(name: string) {
    let endpoint = `${this.apiEndpoints.products.search}?name=${name}`
    return this.get<ApiResGetProductsModel>(endpoint);
  }

  public getStockLevel(min?: number, max?: number) {
      let endpoint = this.apiEndpoints.products.stockLevel+"?";
      let params: string[] = [];
      if(min != null)
        params.push("min=" + min);
      if(max != null)
        params.push("max=" + max);

      return this.get<ApiResGetProductsModel>(endpoint+params.join("&"));
  }
}
