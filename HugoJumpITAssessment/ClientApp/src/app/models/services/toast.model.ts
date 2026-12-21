import {TemplateRef} from '@angular/core';
import {ToastOptionsModel} from './toastOptions.model';

export class ToastModel{
  content: string | TemplateRef<any>;
  options: ToastOptionsModel;
  constructor(content: string | TemplateRef<any>, options: ToastOptionsModel) {
    this.content = content;
    this.options = options;
  }
}
