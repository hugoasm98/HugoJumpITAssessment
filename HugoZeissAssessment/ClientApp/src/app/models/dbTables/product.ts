export class ProductModel
{
  id: number;
  quantity?: number;
  name: string;

  constructor(quantity?: number, name?: string) {
    this.id = 0;
    this.quantity = quantity ?? undefined;
    this.name = name ?? "";
  }

  get isNameValid(){
    return this.name?.trim().length > 0;
  }

  get isQuantityValid(){
    return this.quantity != null && this.quantity >= 0;
  }
}
