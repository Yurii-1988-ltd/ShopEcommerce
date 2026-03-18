import {Brand} from './Brands';
import {Type} from './Type';

export interface Product{
  id: string;
  name: string;
  summary: string| null;
  description: string| null;
  imageFile: string;
  brand: Brand;
  type: Type;
  price: number;
  currency:string;
  status: 'Active'|'Inactive'|'Out of Stock'|'Archived';
  createDate:string
}
