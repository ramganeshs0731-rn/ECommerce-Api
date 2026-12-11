import { Directive, ElementRef, Input, OnChanges, inject } from '@angular/core';

@Directive({
  selector: '[appHighlightInactive]',
  standalone: true
})
export class HighlightInactiveDirective implements OnChanges {
  private readonly el = inject(ElementRef<HTMLElement>);

  @Input() appHighlightInactive = true;

  ngOnChanges(): void {
    this.el.nativeElement.style.opacity = this.appHighlightInactive ? '1' : '0.6';
  }
}