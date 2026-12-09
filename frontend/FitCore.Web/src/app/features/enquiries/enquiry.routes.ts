import { Routes } from "@angular/router";
import { EnquiryList } from "./enquiry-list/enquiry-list";
import { EnquiryForm } from "./enquiry-form/enquiry-form";
import { EnquiryDetails } from "./enquiry-details/enquiry-details";

export const ENQUIRY_ROUTES: Routes = [
  {
    path: '',
    component: EnquiryList
  },
  {
    path: 'create',
    component: EnquiryForm
  },
  {
    path: 'edit/:id',
    component: EnquiryForm
  },
  {
    path: 'details/:id',
    component: EnquiryDetails
  }
];