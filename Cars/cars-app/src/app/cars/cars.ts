import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';

@Component({
  selector: 'app-cars',
  templateUrl: './cars.html',
  imports: [CommonModule],
  standalone: true,
  styleUrls: ['./cars.css']
})
export class Cars {

  // A simple list of cars
  cars = [
    { name: 'Tesla Model 3', price: 40000, color: 'Red' },
    { name: 'BMW M3', price: 60000, color: 'Blue' },
    { name: 'Audi R8', price: 120000, color: 'Black' }
  ];

  // Simple function to handle button click
  buyCar(carName: string) {
    alert('You selected: ' + carName);
  }

}