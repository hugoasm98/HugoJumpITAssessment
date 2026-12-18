import {Component, inject, OnInit, TemplateRef} from '@angular/core';
import {ToastService} from '../../services';
import {ToastModel} from '../../models';
import {NgbToast} from '@ng-bootstrap/ng-bootstrap';
import {NgTemplateOutlet} from '@angular/common';

@Component({
  selector: 'app-toast',
  template: `
    @for (toast of toastService.toasts(); track toast) {
      <ngb-toast
        [class]="toast.options.className"
        [autohide]="true"
        [delay]="toast.options.delay || 5000"
        (hidden)="toastService.remove(toast)"
      >
        @if (isTemplate(toast)) {
          <ng-template [ngTemplateOutlet]="getTemplateContent(toast)"/>
        } @else {
          <b>{{ toast.content }}</b>
        }
      </ngb-toast>
    }
    \`
  `,
  imports: [
    NgTemplateOutlet,
    NgbToast
  ],
  host: {class: 'toast-container position-fixed top-0 end-0 p-3', style: 'z-index: 1200'}
})
export class ToastComponent {
  readonly toastService = inject(ToastService);

  isTemplate(toast: ToastModel){
    return toast.content instanceof TemplateRef;
  }

  getTemplateContent(toast: ToastModel){
    return toast.content as TemplateRef<any>;
  }
}
