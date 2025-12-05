import { Component } from '@angular/core';
import { Header } from '../header/header';

@Component({
  selector: 'app-items-details',
  imports: [Header],
  templateUrl: './items-details.html',
  styleUrl: './items-details.css',
  standalone: true,
})
export class ItemsDetails {}
