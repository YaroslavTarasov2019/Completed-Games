import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { LoginService } from '../../../services/auth/login/login.service';
import { LoginRequest } from '../../../models/auth/login-request.model';
//import { ViewChild } from '@angular/core';
//import { ToastComponent } from '../../shared/toast/toast.component';

import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
//import { LoginRequest } from '../../../models/auth/login-request.model';
import { LoginResponse } from '../../../models/auth/login-response.model';
import { environment } from '../../../../environments/environment';
import { Observable } from 'rxjs/internal/Observable';

@Component({
  selector: 'app-authorization',
  standalone: false,
  templateUrl: './authorization.component.html',
  styleUrl: './authorization.component.css'
})
export class AuthorizationComponent {
  //@ViewChild('toast') toastComponent!: ToastComponent;

  passwordVisible: boolean = false;

  loginForm: LoginRequest = {
    Name: '',
    Password: ''
  };

  showResetForm: boolean = false;
  showLoginForm: boolean = true;

  constructor(private cookieHelper: CookieHelperService, private http: HttpClient, private router: Router) {
    const userId = this.cookieHelper.getCookie('id_user');

    if (userId) {
      this.router.navigate(['/main']);
    }
  
  }

  togglePasswordVisibility() {
    this.passwordVisible = !this.passwordVisible;
  }

  onSubmit() {    
    this.submitUserData(this.loginForm).subscribe(response => {      
        localStorage.setItem('token', response.token);
        this.cookieHelper.setCookie('id_user', response.id.toString(), 0.99);
        this.router.navigate(['/main']);
        console.error('Error:');
      }, error => {
        console.error('Error:', error);
   //     this.toastComponent.show('Неправильний логін або пароль!');
      });
  }

  showResetPassword() {
    this.showResetForm = true;
    this.showLoginForm = false;
  }

  showLogin() {
    this.showLoginForm = true;
    this.showResetForm = false;
  }




  private apiUrl = `${environment.apiUrl}/Authentication/login`; // Путь к вашему API


  submitUserData(data: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(this.apiUrl, data, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json'
      })
    });
  }
}
