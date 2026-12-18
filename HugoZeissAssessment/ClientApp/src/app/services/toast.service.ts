import {Service, signal} from '@angular/core';
import {ToastModel, ToastOptionsModel} from '../models/services';
import {ToastBackgroundsEnum} from '../models';

@Service()
export class ToastService {
  defaultDelay: number = 5000;
  defaultOptions: ToastOptionsModel = {className: ToastBackgroundsEnum.Success, delay: this.defaultDelay };
  private readonly _toasts = signal<ToastModel[]>([]);
  readonly toasts = this._toasts.asReadonly();

  show(toast: ToastModel) {
    this._toasts.update((toasts) => [...toasts, toast]);
  }

  remove(toast: ToastModel) {
    this._toasts.update((toasts) => toasts.filter((t) => t !== toast));
  }

  clear() {
    this._toasts.set([]);
  }
}
