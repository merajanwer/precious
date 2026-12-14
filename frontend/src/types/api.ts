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

export interface PaperItem {
  pid: number;
  paperName: string;
  time?: number | null;
  noOfQuestion?: number | null;
  orders?: number | null;
  examDate?: string | null;
  examTime?: string | null;
}

export interface CoursePaperMapping {
  mid: number;
  courseId: number;
  courseName: string;
  pid: number;
  paperName: string;
  time?: number | null;
  orders?: number | null;
  examDate?: string | null;
  examTime?: string | null;
}

export interface StudentSummary {
  studentId: number;
  formNo: string;
  rollNo: string;
  serialNo: string;
  candidateName: string;
  fatherName: string;
  dateOfBirth: string;
  studentHomeNo: string;
  courseEnrolled: string;
  courseId?: number | null;
  periodFromTo: string;
  totalFee: string;
  fvid?: number | null;
  centerName?: string | null;
  isShow: boolean;
  isAdmit: boolean;
  isProjectShow: boolean;
  admissionDate?: string | null;
}

export interface StudentDetail {
  studentId: number;
  formNo: string;
  rollNo: string;
  serialNo: string;
  candidateName: string;
  fatherName: string;
  motherName: string;
  dateOfBirth: string;
  gender: string;
  religion: string;
  category: string;
  email: string;
  permanentAddress: string;
  postalAddress: string;
  studentHomeNo: string;
  fatherMob: string;
  educationalQualification: string;
  computerSkills: string;
  highSchoolYear: string;
  interYear: string;
  courseId?: number | null;
  courseEnrolled: string;
  semester: string;
  noOfMonths: string;
  periodFromTo: string;
  totalFee: string;
  regFeePaid: string;
  downPaymentPaid: string;
  noOfInstallments: string;
  monthlyInstallment: string;
  remark: string;
  stateId?: number | null;
  cityId?: number | null;
  villageId?: number | null;
  fid?: number | null;
  fcid?: number | null;
  fvid?: number | null;
  centerName?: string | null;
  cityName?: string | null;
  stateName?: string | null;
  isShow: boolean;
  isAdmit: boolean;
  isProjectShow: boolean;
  admissionDate?: string | null;
}

export interface CreateStudentResponse {
  studentId: number;
  formNo: string;
  rollNo: string;
  serialNo: string;
  initialPassword: string;
  isVerified: boolean;
}
