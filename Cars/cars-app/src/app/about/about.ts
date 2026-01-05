import { Component } from '@angular/core';

@Component({
  selector: 'app-about',
  imports: [],
  templateUrl: './about.html',
  styleUrl: './about.css',
})
export class About {
  // Simple data to display
  companyName = 'Luxury Cars International';
  companyEmail = 'contact@luxurycars.com';
  companyPhone = '+1 555-123-4567';
}
