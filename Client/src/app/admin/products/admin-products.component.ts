import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpParams } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { map } from 'rxjs';

import { Product } from '../../store/models/Product';
import { Brand } from '../../store/models/Brands';
import { Type } from '../../store/models/Type';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-products.component.html',
  styleUrls: ['./admin-products.component.scss'],
})
export class ProductsComponent implements OnInit {

  private readonly apiUrl = '/AdminCatalog';
  private readonly http = inject(HttpClient);

  products: Product[] = [];
  brands: Brand[] = [];
  types: Type[] = [];

  pageIndex = 1;
  pageSize = 5;
  totalItems = 0;

  search = '';
  filterBrand = '';
  filterType = '';

  modalOpen = false;
  editingProduct: Product = this.emptyProduct();

  ngOnInit() {
    this.loadFilters();
    this.loadProducts();
  }

  emptyProduct(): Product {
    return {
      id: '',
      name: '',
      summary: '',
      description: '',
      imageFile: '',
      brand: { id: '', name: '' },
      type: { id: '', name: '' },
      price: 0,
      currency: 'USD',
      status: 'Active',
      createDate: new Date().toISOString()
    };
  }

  loadFilters() {
    this.http.get<Brand[]>(`${this.apiUrl}/brands`)
      .subscribe(res => this.brands = res);

    this.http.get<Type[]>(`${this.apiUrl}/types`)
      .subscribe(res => this.types = res);
  }

  loadProducts() {

    let params = new HttpParams()
      .set('pageIndex', this.pageIndex)
      .set('pageSize', this.pageSize);

    if (this.search)
      params = params.set('search', this.search);

    if (this.filterBrand)
      params = params.set('brandId', this.filterBrand);

    if (this.filterType)
      params = params.set('typeId', this.filterType);

    this.http.get<Product[]>(`${this.apiUrl}`, { params })
      .pipe(
        map(products =>
          products.map(p => this.transformProduct(p))
        )
      )
      .subscribe(products => {
        this.products = products;
        this.totalItems = products.length;
      });
  }

  prevPage() {
    if (this.pageIndex > 1) {
      this.pageIndex--;
      this.loadProducts();
    }
  }

  nextPage() {
    const totalPages = Math.ceil(this.totalItems / this.pageSize);

    if (this.pageIndex < totalPages) {
      this.pageIndex++;
      this.loadProducts();
    }
  }

  applyFilters() {
    this.pageIndex = 1;
    this.loadProducts();
  }

  transformProduct(product: Product): Product {
    return {
      ...product,
      createDate: new Date(product.createDate).toISOString()
    };
  }

  deleteProduct(product: Product) {

    if (!confirm(`Are you sure you want to delete "${product.name}"?`))
      return;

    this.http.delete(`${this.apiUrl}/${product.id}`)
      .subscribe(() => {
        this.products = this.products.filter(p => p.id !== product.id);
      });
  }

  openModal(product?: Product) {
    this.editingProduct = product
      ? { ...product }
      : this.emptyProduct();

    this.modalOpen = true;
  }

  closeModal() {
    this.modalOpen = false;
    this.editingProduct = this.emptyProduct();
  }

  saveProduct() {

    if (this.editingProduct.id) {

      this.http.put<Product>(
        `${this.apiUrl}/${this.editingProduct.id}`,
        this.editingProduct
      ).subscribe(() => {
        this.loadProducts();
        this.closeModal();
      });

    } else {

      this.http.post<Product>(
        `${this.apiUrl}`,
        this.editingProduct
      ).subscribe(() => {
        this.loadProducts();
        this.closeModal();
      });

    }
  }

  getStatusClass(status: string) {

    switch (status.toLowerCase()) {

      case 'active':
        return 'status-active';

      case 'inactive':
        return 'status-inactive';

      case 'out of stock':
        return 'status-out-of-stock';

      case 'archived':
        return 'status-archived';

      default:
        return '';
    }
  }

  get totalPages() {
    return Math.ceil(this.totalItems / this.pageSize);
  }
}
