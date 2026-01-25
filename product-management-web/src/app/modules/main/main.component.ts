import { Component, inject } from '@angular/core';
import {
  AddNewProductRequestBodyDtoType,
  FormFieldConfig,
  FormsBuilderComponent,
  Product,
} from '@/shared';
import { ToastrService } from 'ngx-toastr';
import { ProductService, SseService } from '@/services';
import {
  AddProductFormComponent,
  ProductListComponent,
  ProductListFilterComponent,
  ProductListSummaryComponent,
} from './components';
import { Subscription } from 'rxjs';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'pmw-main',
  imports: [
    ProductListComponent,
    ProductListFilterComponent,
    ProductListSummaryComponent,
    AddProductFormComponent,
    FormsBuilderComponent,
  ],
  templateUrl: './main.component.html',
  styleUrl: './main.component.scss',
})
export class MainComponent {
  toastService = inject(ToastrService);
  productService = inject(ProductService);
  sseService = inject(SseService);
  private sub?: Subscription;

  listProduct: Product[] = [];

  filterListProductBy: string | null = null;
  formFields = formFields;
  newProduct: AddNewProductRequestBodyDtoType = {
    name: '',
    sku: '',
    price: 0,
    stock: 0,
    category: '',
  };

  ngOnInit() {
    this.fetchListProduct();
    this.sub = this.sseService.connect(`${environment.apiBaseUrl}/api/sse/product`).subscribe({
      next: (msg) => {
        this.fetchListProduct();
      },
      error: () => {
        console.error('SSE disconnected ❌ Error');
      },
    });
  }

  fetchListProduct() {
    this.productService.listProduct(this.filterListProductBy).subscribe({
      next: (response) => {
        this.listProduct = response;
      },
      error: (error) => {
        console.error(error);
      },
    });
  }

  handleAddProductFormChange(event: AddNewProductRequestBodyDtoType) {
    this.newProduct = event;
    console.log(event);
  }

  handleClickAddButton() {
    this.productService.addNewProduct(this.newProduct).subscribe({
      next: () => {
        this.fetchListProduct();
        this.toastService.success('ขายสำเร็จ');
      },
      error: (error) => {
        console.error(error);
        this.toastService.error('ขายไม่สำเร็จ');
      },
    });
  }

  async handleClickActionButton(sku: string) {
    this.productService.sellProduct(sku).subscribe({
      next: () => {
        this.fetchListProduct();
        this.toastService.success('ขายสำเร็จ');
      },
      error: (error) => {
        console.error(error);
        this.toastService.error('ขายไม่สำเร็จ');
      },
    });
  }

  columnDisplayNames: { [key: string]: string } = {
    name: 'Product Name',
    sku: 'SKU',
    price: 'Price',
    stock: 'Stock',
    category: 'Category',
    createdAt: 'Create at',
  };

  handleSelectChangeValue(event: string) {
    this.filterListProductBy = event;
    this.fetchListProduct();
  }
}

export const formFields: FormFieldConfig[] = [
  {
    key: 'name',
    label: 'ชื่อสินค้า',
    type: 'text',
    placeholder: 'กรอกชื่อสินค้า',
    value: null,
    validation: (value: string) => {
      const isValidLength = value?.length >= 1;
      return isValidLength;
    },
  },
  {
    key: 'sku',
    label: 'SKU',
    type: 'text',
    placeholder: 'กรอก SKU',
    value: null,
    validation: (value: string) => {
      const isValidLength = value?.length >= 3;
      return isValidLength;
    },
  },
  {
    key: 'price',
    label: 'ราคา',
    type: 'number',
    placeholder: 'กรอกราคา',
    value: 0,
    validation: (value: number) => {
      return value !== null && value >= 0;
    },
  },
  {
    key: 'stock',
    label: 'สต๊อก',
    type: 'number',
    placeholder: 'กรอกสต๊อก',
    value: 0,
    validation: (value: number) => {
      return value !== null && value >= 0;
    },
  },
  {
    key: 'category',
    label: 'หมวดหมู่',
    type: 'select',
    placeholder: 'เลือกหมวดหมู่',
    value: null,
    selectOptions: ['อาหาร', 'เครื่องดื่ม', 'ของใช้', 'เสื้อผ้า'],
    validation: (value: string) => {
      const isValidLength = value?.length >= 1;
      return isValidLength;
    },
  },
];
