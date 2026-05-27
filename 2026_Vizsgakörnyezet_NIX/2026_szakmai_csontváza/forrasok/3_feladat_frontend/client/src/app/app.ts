import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/service';
import { Model } from './models/model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  
  // items: Item[] = [];
  errorMessage: string = '';
  searchId: number | null = null;
  // searchName: string = '';

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {

  }

  loadById(): void {
    if (!this.searchId) {
      return
    }
    this.apiService.getById(this.searchId).subscribe({
      next: (data) => {
        
      },
      error: (data) => {

      }
    })
  }


}