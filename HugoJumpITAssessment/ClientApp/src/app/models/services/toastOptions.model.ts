import {ToastBackgroundsEnum} from '../enums';

export class ToastOptionsModel{
  className: string;
  delay: number;
  data?: any;
  constructor(className: string, delay: number, data?: any) {
    this.className = className;
    this.delay = delay;
    this.data = data;
  }
}
