import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { EnquiryService } from '../../../core/services/enquiry';
import { ActivatedRoute, Router } from '@angular/router';
import { Enquiry, EnquiryStatus } from '../../../core/models/enquiry.model';

@Component({
  selector: 'app-enquiry-details',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './enquiry-details.html',
  styleUrl: './enquiry-details.scss',
})
export class EnquiryDetails implements OnInit {
  private service = inject(EnquiryService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  enquiry?: Enquiry;
  loading = false;
  readonly EnquiryStatus = EnquiryStatus;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.loading = true;

      this.service.getById(id).subscribe({
        next: result => {
          this.enquiry = result;
          this.loading = false;
        },
        error: () => this.loading = false
      });
    }
  }

  back(): void {
    this.router.navigate(['/enquiries']);
  }
}
