import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

// @Injectable makes this class available to the rest of the app
@Injectable({
  providedIn: 'root'
})
export class CarsService {
  // 1. Inject the HTTP client so we can make requests
  private http = inject(HttpClient);

  // 2. Create a method to get the data
  getCars() {
    // Returns an 'Observable' (stream of data)
    // Replace the string below with your real API URL
    return this.http.get('https://localhost:7239/api/Car');
  }
}