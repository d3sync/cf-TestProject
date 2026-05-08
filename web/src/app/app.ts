import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Vendor, VendorsApi } from './vendors.api';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
})
export class App {
  private api = inject(VendorsApi);

  vendors = signal<Vendor[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  draft: Vendor = { id: '', name: '', address: '' };
  editing = signal<string | null>(null);

  ngOnInit() {
    this.refresh();
  }

  refresh() {
    this.loading.set(true);
    this.error.set(null);
    this.api.list().subscribe({
      next: (v) => { this.vendors.set(v); this.loading.set(false); },
      error: (e) => { this.error.set(this.toMessage(e)); this.loading.set(false); },
    });
  }

  submit() {
    const v = { ...this.draft };
    if (!v.id || !v.name) {
      this.error.set('Id and Name are required.');
      return;
    }
    const done = () => { this.resetForm(); this.refresh(); };
    const fail = (e: any) => this.error.set(this.toMessage(e));

    if (this.editing()) {
      this.api.update(v).subscribe({ next: done, error: fail });
    } else {
      this.api.create(v).subscribe({ next: done, error: fail });
    }
  }

  edit(v: Vendor) {
    this.draft = { ...v };
    this.editing.set(v.id);
    this.error.set(null);
  }

  remove(v: Vendor) {
    if (!confirm(`Delete vendor "${v.name}"?`)) return;
    this.api.remove(v.id).subscribe({
      next: () => this.refresh(),
      error: (e) => this.error.set(this.toMessage(e)),
    });
  }

  resetForm() {
    this.draft = { id: '', name: '', address: '' };
    this.editing.set(null);
    this.error.set(null);
  }

  private toMessage(e: any): string {
    return e?.error?.message || e?.error?.detail || e?.message || 'Request failed.';
  }
}
