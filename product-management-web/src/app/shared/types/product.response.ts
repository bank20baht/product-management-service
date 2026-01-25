export type Product = {
  id: string;
  name: string;
  sku: string;
  price: number;
  stock: number;
  category: string;
  createAt: string;
};

export type SellProductRequestBodyDto = {
  sku: string;
  quantity: number;
};

export type AddNewProductRequestBodyDtoType = {
  name: string;
  sku: string;
  price: number;
  stock: number;
  category: string;
};
