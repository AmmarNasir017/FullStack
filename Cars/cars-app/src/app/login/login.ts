import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms'; // <--- 1. IMPORT THIS

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule], // <--- 2. ADD IT HERE
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class Login {

  // Variables to hold user input
  username = '';
  password = '';

  // Function to run when button is clicked
  onLogin() {
    if (this.username === 'admin' && this.password === '1234') {
      alert('Login Successful!');
    } else {
      alert('Wrong username or password.');
    }
  }

}