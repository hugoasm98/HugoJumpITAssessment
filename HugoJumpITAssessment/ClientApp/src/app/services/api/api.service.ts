import {inject, Service} from '@angular/core';
import {HttpClient, HttpErrorResponse, HttpHeaders} from '@angular/common/http';
import {ToastService} from '../toast.service';
import {catchError, Observable, tap, throwError} from "rxjs";
import {ToastBackgroundsEnum, ToastModel, ToastOptionsModel} from '../../models';
import {JsonLoader} from '../../config';


@Service()
export class ApiService {
  private http = inject(HttpClient);
  private toastService = inject(ToastService);

  private apiUrl: string = 'http://localhost:5055/api';
  public apiEndpoints: any = JsonLoader.apiEndpoints;
  constructor() {}

  //This can be further extended to support an ApiResponseModel that has messages and other attributes
  private handleOKResponse() {
    let toastOptions = new ToastOptionsModel(ToastBackgroundsEnum.Success, 5000);
    let toast = new ToastModel("Success!", toastOptions);
    this.toastService.show(toast);
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    let toastOptions = new ToastOptionsModel(ToastBackgroundsEnum.Error, 5000);
    let toast = new ToastModel(error.message, toastOptions);
    this.toastService.show(toast);
    return throwError(() => error.message);
  }

  //When I build my ApiService I like to have it ready to either send files or the standard JSON
  private getRequestOptions(hasContentType?: boolean): {headers: HttpHeaders} {
    let headers = new HttpHeaders();
    if (hasContentType)
      headers = headers.set('Content-Type', 'application/json');
    return {headers};
  }

  public get<T>(endpoint: string): Observable<T>{
    let url = `${this.apiUrl}/${endpoint}`;
    return this.http.get<T>(url, this.getRequestOptions(true)).pipe(
      catchError((error: HttpErrorResponse) => this.handleError(error)),
      tap(() => this.handleOKResponse())
    );
  }

  public post<T>(endpoint: string, body: any): Observable<T>{
    let url = `${this.apiUrl}/${endpoint}`;
    return this.http.post<T>(url, body, this.getRequestOptions(true)).pipe(
      catchError((error: HttpErrorResponse) => this.handleError(error)),
      tap(() => this.handleOKResponse())
    );
  }

  public put<T>(endpoint: string, body: any): Observable<T>{
    let url = `${this.apiUrl}/${endpoint}`;
    return this.http.put<T>(url, body, this.getRequestOptions(true)).pipe(
      catchError((error: HttpErrorResponse) => this.handleError(error)),
      tap(() => this.handleOKResponse())
    );
  }

  public delete<T>(endpoint: string, id: number): Observable<T>{
    let url = `${this.apiUrl}/${endpoint}/${id}`;
    return this.http.delete<T>(url, this.getRequestOptions(true)).pipe(
      catchError((error: HttpErrorResponse) => this.handleError(error)),
      tap(() => this.handleOKResponse())
    );
  }

  public formatEndpoint(endpoint: string, ...args: any[]): string {
    if(args == null)
      return endpoint.replace('/{id}', '');
    return endpoint.replace(/{(\d+)}/g, (match, index) => {
      const argIndex = parseInt(index, 10);
      return args[argIndex] !== undefined ? args[argIndex] : match;
    });
  }
}
