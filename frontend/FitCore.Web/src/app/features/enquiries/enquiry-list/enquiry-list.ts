import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { EnquiryService } from '../../../core/services/enquiry';
import { Enquiry, EnquiryStatus } from '../../../core/models/enquiry.model';

@Component({
  selector: 'app-enquiry-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './enquiry-list.html',
  styleUrl: './enquiry-list.scss',
})
export class EnquiryList implements OnInit {
  private enquiryService = inject(EnquiryService);
  private router = inject(Router);

  enquiries: Enquiry[] = [];
  filteredEnquiries: Enquiry[] = [];

  searchText = '';
  selectedStatus = '';

  loading = false;
  errorMessage = '';

  readonly EnquiryStatus = EnquiryStatus;

  ngOnInit(): void {
    this.loadEnquiries();
  }

  loadEnquiries(): void {
    this.loading = true;
    this.errorMessage = '';

    this.enquiryService.getAll().subscribe({
      next: result => {
        this.enquiries = result;
        this.applyFilters();
        this.loading = false;
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to load enquiries.';
        this.loading = false;
      }
    });
  }

  applyFilters(): void {
    const search = this.searchText.toLowerCase().trim();

    this.filteredEnquiries = this.enquiries.filter(x => {
      const matchesSearch =
        !search ||
        x.name.toLowerCase().includes(search) ||
        x.mobileNumber.toLowerCase().includes(search) ||
        x.enquiryNumber.toLowerCase().includes(search);

      const matchesStatus =
        !this.selectedStatus ||
        x.status.toString() === this.selectedStatus;

      return matchesSearch && matchesStatus;
    });
  }

  addEnquiry(): void {
    this.router.navigate(['/enquiries/create']);
  }

  editEnquiry(id: string): void {
    this.router.navigate(['/enquiries/edit', id]);
  }

  viewEnquiry(id: string): void {
    this.router.navigate(['/enquiries/details', id]);
  }

  convertEnquiry(enquiry: Enquiry): void {
    if (enquiry.status === EnquiryStatus.Converted) {
      return;
    }

    if (!confirm(`Convert ${enquiry.name} into a member?`)) {
      return;
    }

    this.enquiryService.convert(enquiry.id).subscribe({
      next: result => {
        alert(`Member created successfully. Member ID: ${result.memberId}`);
        this.loadEnquiries();
      },
      error: error => {
        alert(error.error?.message || 'Unable to convert enquiry.');
      }
    });
  }

  getStatusName(status: EnquiryStatus): string {
    return EnquiryStatus[status] ?? 'Unknown';
  }

  get newEnquiriesCount(): number {
  return this.enquiries.filter(
    e => e.status === EnquiryStatus.New
  ).length;
}

get contactedEnquiriesCount(): number {
  return this.enquiries.filter(
    e => e.status === EnquiryStatus.Contacted
  ).length;
}

get followUpEnquiriesCount(): number {
  return this.enquiries.filter(
    e => e.status === EnquiryStatus.FollowUp
  ).length;
}

get convertedEnquiriesCount(): number {
  return this.enquiries.filter(
    e => e.status === EnquiryStatus.Converted
  ).length;
}
}
