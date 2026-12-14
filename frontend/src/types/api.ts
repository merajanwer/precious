export type LoginPortal = 1 | 2 | 3 | 4;

export interface UserProfile {
  subjectId: string;
  username: string;
  displayName: string;
  role: 'Admin' | 'ClientOperator' | 'Franchisee' | 'Student' | 'ExamCandidate' | string;
  franchiseeId?: number | null;
  franchiseeCode?: string | null;
  villageId?: number | null;
  studentId?: number | null;
  rollNo?: string | null;
}

export interface LoginResponse {
  accessToken: string;
  expiresAtUtc: string;
  user: UserProfile;
}

export interface StateItem {
  id: number;
  stateName: string;
}

export interface CityItem {
  cid: number;
  cityName: string;
  stateId: number;
  stateName: string;
}

export interface VillageItem {
  vid: number;
  villageName: string;
  cityId: number;
  cityName: string;
  stateId: number;
  stateName: string;
}

export interface CourseCatalogItem {
  courseId: number;
  courseName: string;
  courseFullName: string;
  price?: number | null;
  semester?: string | null;
  noOfMonths?: number | null;
}

export interface StudentVerification {
  studentId: number;
  formNo: string;
  rollNo: string;
  candidateName: string;
  fatherName: string;
  dateOfBirth: string;
  courseName: string;
  periodFromTo: string;
  isVerified: boolean;
  isAdmitEligible: boolean;
  isProjectSubmitted: boolean;
  statusMessage: string;
}

export interface PublicResult {
  resultId: number;
  studentId: number;
  rollNo: string;
  candidateName: string;
  fatherName: string;
  courseName: string;
  periodFromTo: string;
  total?: number | null;
  percentage?: number | null;
  divisions?: string | null;
  isProjectSubmitted: boolean;
}

export interface HardwareStatus {
  id: number;
  date: string;
  hid: string;
  customerName: string;
  productItemName: string;
  problem: string;
  amountCharged: number;
  amountReceived: number;
  dueAmount: number;
  productStatus: string;
  warrantyStatus: string;
  deliveryDate?: string | null;
  remark?: string | null;
}

export interface StudentEnquiry {
  sid: number;
  candidateName: string;
  dateEnquire: string;
  fullAddress: string;
  contact: string;
  qualification: string;
  parentOccupa: string;
  course: string;
  media: string;
  remark: string;
  follow1?: string | null;
  date1?: string | null;
  follow2?: string | null;
  date2?: string | null;
  follow3?: string | null;
  date3?: string | null;
}

export interface MetaTagRecord {
  id: number;
  page: string;
  title: string;
  descriptions: string;
  keywords: string;
  author: string;
  copyright: string;
  robots: string;
  googleSiteVerification: string;
  msValidate: string;
}
