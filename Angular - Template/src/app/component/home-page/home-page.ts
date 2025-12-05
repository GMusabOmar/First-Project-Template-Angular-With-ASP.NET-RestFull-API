import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ItemsBox } from '../items-box/items-box';
import { clsItemService } from '../../services/item-service';
import { IProduct } from '../../services/general-objects';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-home-page',
  imports: [CommonModule, ItemsBox],
  templateUrl: './home-page.html',
  styleUrl: './home-page.css',
  standalone: true,
})
export class HomePage implements OnInit {
  constructor(private service: clsItemService) {}
  myItems!: Observable<IProduct[]>;
  ngOnInit(): void {
    this.myItems = this.service.GetAllData();
  }
}
