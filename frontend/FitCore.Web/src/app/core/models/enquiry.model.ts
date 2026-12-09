export enum EnquiryStatus {
  New = 1,
  Contacted = 2,
  FollowUp = 3,
  Converted = 4,
  Lost = 5
}

export interface Enquiry {
  id: string;
  enquiryNumber: string;
  name: string;
  mobileNumber: string;
  email?: string;
  gymId: string;
  branchId: string;
  membershipPlan?: string;
  enquirySource: string;
  enquiryDate: string;
  followUpDate?: string;
  status: EnquiryStatus;
  remarks?: string;
  memberId?: string;
  convertedAt?: string;
}

export interface CreateEnquiryRequest {
  gymId?: string;
  branchId: string;
  name: string;
  mobileNumber: string;
  email?: string;
  membershipPlan?: string;
  enquirySource: string;
  followUpDate?: string;
  remarks?: string;
}

export interface UpdateEnquiryRequest {
  gymId?: string;
  branchId: string;
  name: string;
  mobileNumber: string;
  email?: string;
  membershipPlan?: string;
  enquirySource: string;
  followUpDate?: string;
  status: EnquiryStatus;
  remarks?: string;
}

export interface EnquiryDashboard {
  total: number;
  new: number;
  contacted: number;
  followUp: number;
  converted: number;
  lost: number;
}