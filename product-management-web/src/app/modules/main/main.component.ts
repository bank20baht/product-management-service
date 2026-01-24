import { Component, inject } from '@angular/core';
import { ProductListComponent } from './components/product-list/product-list.component';
import { Product } from '@/shared';
import { ToastrService } from 'ngx-toastr';
import { ProductService } from '@/services';

@Component({
  selector: 'pmw-main',
  imports: [ProductListComponent],
  templateUrl: './main.component.html',
  styleUrl: './main.component.scss',
})
export class MainComponent {
  toastService = inject(ToastrService);
  productService = inject(ProductService);

  listProduct: Product[] = [];

  ngOnInit() {
    this.productService.listProduct().subscribe({
      next: (response) => {
        this.listProduct = response;
      },
      error: (error) => {
        console.error(error);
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

  currentPage = 1;
  pageSize = 10;
  totalPages = 1;
}
