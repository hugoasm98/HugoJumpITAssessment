import {Component} from '@angular/core';
import {ProductsComponent} from './components/products/products.component';

@Component({
  selector: 'app-root',
  styleUrl: './app.scss',
  imports: [
    ProductsComponent
  ],
  templateUrl: './app.html'
})
export class App {

}
