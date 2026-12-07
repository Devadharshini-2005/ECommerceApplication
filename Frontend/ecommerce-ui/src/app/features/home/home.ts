
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {
  categories = [
    { name: 'Electronics', icon: '💻', description: 'Latest gadgets and devices', color: 'blue' },
    { name: 'Fashion', icon: '👕', description: 'Style for every occasion', color: 'pink' },
    { name: 'Home & Living', icon: '🏠', description: 'Make your space beautiful', color: 'green' },
    { name: 'Accessories', icon: '⌚', description: 'Complete your look', color: 'orange' }
  ];
}
