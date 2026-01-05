import { Component } from '@angular/core';

@Component({
  selector: 'app-home',
  imports: [],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  // Variables for text
  title = 'Welcome to Cars App';
  subtitle = 'Find the best cars here.';

  // Variable for image
  carImage = 'https://images.unsplash.com/photo-1542362567-b07e54358753?w=400';

  // Function for button click
  clicked() {
    alert('You clicked the button!');
  }
}
