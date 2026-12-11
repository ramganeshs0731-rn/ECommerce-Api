import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-header',
  standalone: true,
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class HeaderComponent {
  @Input() appTitle = 'E-Commerce Admin Portal';
  @Output() notify = new EventEmitter<string>();

  onNotificationClick(): void {
    this.notify.emit('Header action clicked');
  }
}