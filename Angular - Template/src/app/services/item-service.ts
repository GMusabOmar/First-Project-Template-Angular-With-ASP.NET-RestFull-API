import { Injectable } from '@angular/core';
import { IProduct } from './general-objects';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class clsItemService {
  private APiURL: string = 'http://localhost:5075/api/AngularForAPI/GetAllData';
  constructor(private http: HttpClient) {}
  GetAllData(): Observable<IProduct[]> {
    return this.http.get<IProduct[]>(this.APiURL);
  }
}
