import { Component, Input, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GameInDetail, Platform, PlatformDto } from '../../models/gameInDetail.model';
import { DLC } from '../../models/dlc.model';
import { Achivment } from '../../models/achivment.model';
import { CookieHelperService } from '../../services/cookie/cookie-helper.service';

@Component({
  selector: 'app-details-add-picture-to-game',
  standalone: false,
  templateUrl: './details-add-picture-to-game.component.html',
  styleUrl: './details-add-picture-to-game.component.css'
})
export class DetailsAddPictureToGameComponent {
  @Input() id: number = 0;
  
  private apiUrl2 = `${environment.apiUrl}/File`; // URL к вашему API

  constructor(private http: HttpClient) {   }

  selectedFile: File | null = null;
  uploadedFileName: string | null = null;
  uploadedFileId: number | null = null;

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file && file.type.startsWith('image/')) {
      this.selectedFile = file;
    } else {
      alert('Тільки зображення (png, jpg и т.д.)');
      this.selectedFile = null;
    }
  }

  onUpload() {
    if (!this.selectedFile) return;

    const formData = new FormData();
    formData.append('file', this.selectedFile);
    formData.append('gameId', String(this.id ?? '0'));

    this.http.post<any>(`${this.apiUrl2}/upload`, formData).subscribe({
      next: (res) => {
        console.log('Файл завантажен:', res);
        this.uploadedFileName = res.fileName;
        this.uploadedFileId = res.fileId;
      },
      error: (err) => {
        console.error('Помилка:', err);
        alert('Помилка завантаження');
      }
    });
  }
}
