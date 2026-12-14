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

export interface QuestionPaperItem {
  questId: number;
  question: string;
  op1: string;
  op2: string;
  op3?: string | null;
  op4?: string | null;
  rightAns: string;
  courseId?: number | null;
  courseName?: string | null;
  pid?: number | null;
  paperName?: string | null;
  paperOption: string;
}

export interface CandidateQuestion {
  questId: number;
  question: string;
  op1: string;
  op2: string;
  op3?: string | null;
  op4?: string | null;
  paperOption: string;
}

export interface StartOnlineExamResponse {
  paperId: number;
  paperName: string;
  durationMinutes: number;
  questions: CandidateQuestion[];
}

export interface OnlineExamSubmissionResult {
  paperId: number;
  paperName: string;
  candidateIdentifier: string;
  totalQuestions: number;
  score: number;
  percentage: number;
  status: string;
}

export interface OnlineResultSummary {
  resultId: number;
  rollNo: string;
  paperId: number;
  paperName: string;
  marks: number;
  status: string;
  addedDate?: string | null;
}

export interface BatchSchedule {
  batchId: number;
  batch: string;
  examCentreCode: string;
  examCenterAddress: string;
  reportingTime: string;
  examDuration: string;
  examStartDate?: string | null;
  endDate?: string | null;
  isActive: boolean;
}

export interface ExamFormItem {
  examId: number;
  studentId: number;
  candidateName: string;
  rollNo: string;
  courseName: string;
  nameOfExamApplyFor: string;
  mediumOfExam: string;
  examCentreFirstChoice: string;
  examCentreSecondChoice: string;
  modulesToAppearInExam: string;
  feeDetails: string;
  addedDate?: string | null;
  isActive: boolean;
}

export interface AdmitCardItem {
  eid: number;
  studentId: number;
  examDate?: string | null;
  examTime?: string | null;
  examCenter?: string | null;
  candidateName?: string | null;
  pid: number;
  paperName?: string | null;
  admitBatchWise?: number | null;
  batchId?: number | null;
}

export interface ResultItem {
  resultId: number;
  studentId: number;
  rollNo: string;
  candidateName: string;
  fatherName: string;
  courseName: string;
  periodFromTo: string;
  maxTotal?: number | null;
  publishFlag?: number | null;
  total?: number | null;
  percentage?: number | null;
  divisions?: string | null;
  dated?: string | null;
  centerName?: string | null;
  serialNo?: string | null;
}

export interface MarksheetPrint {
  resultId: number;
  studentId: number;
  rollNo: string;
  serialNo: string;
  candidateName: string;
  fatherName: string;
  courseName: string;
  periodFromTo: string;
  noOfMonths: string;
  centerName: string;
  cityName: string;
  dated?: string | null;
  totalObtained: number;
  totalMaximum: number;
  percentage: number;
  grade: string;
  isPublished: boolean;
  papers: { paperName: string; maximumMarks: number; obtainedMarks: number }[];
}

export interface CertificateRequestItem {
  sid: number;
  mobileNo: string;
  candidateName: string;
  fatherName: string;
  dateOfBirth: string;
  course: string;
  certificateStatus: string;
  certificateFeeStatus: string;
  certificateDeliveryStatus: string;
  certificateDeliveryDate: string;
}

export interface AccountHeadItem {
  accountId: number;
  name: string;
  fid?: number | null;
}

export interface ExpenseVoucherItem {
  voucherNo: number;
  date1?: string | null;
  paidRs: number;
  payBy: string;
  rsInword: string;
  narration: string;
  accountHeadId?: number | null;
  accountHeadName?: string | null;
}

export interface FeePaymentPlanItem {
  ffpId: number;
  studentId: number;
  candidateName: string;
  rollNo: string;
  feeInstallment: string;
  feeDate?: string | null;
}

export interface FeeReceiptItem {
  feeReceiptId: number;
  studentId: number;
  candidateName: string;
  rollNo: string;
  courseName: string;
  cashCheque: string;
  date1?: string | null;
  total: number;
  saleTax: number;
  grandTotal: number;
  remark: string;
}

export interface StudentFeeSummary {
  studentId: number;
  candidateName: string;
  rollNo: string;
  totalCourseFee: number;
  downPaymentPaid: number;
  totalReceiptsPaid: number;
  dueAmount: number;
  estimatedCurrentMonthFine: number;
  receipts: FeeReceiptItem[];
  plans: FeePaymentPlanItem[];
}

export interface FranchiseeAccount {
  id: number;
  franchiseeCode: string;
  franchiseName: string;
  instituteName: string;
  mobileNo: string;
  address: string;
  username: string;
  role: string;
  isActive: boolean;
  villageName?: string | null;
  cityName?: string | null;
  stateName?: string | null;
  walletBalance: number;
}

export interface WalletLedgerEntry {
  id: number;
  franchiseeId: number;
  franchiseName?: string | null;
  walletAmount?: number | null;
  deductAmount?: number | null;
  studentId?: number | null;
  studentName?: string | null;
  remark?: string | null;
  isActive: boolean;
  addedDate?: string | null;
}

export interface StockBookItem {
  id: number;
  bookName: string;
  description1: string;
  balance: number;
  fid?: number | null;
  isActive: boolean;
}

export interface StockIssueItem {
  id: number;
  date1?: string | null;
  studentId?: number | null;
  studentName?: string | null;
  issuedQty: number;
  remarkIfAny: string;
  bookName?: string | null;
}

export interface StockReceiveItem {
  id: number;
  date1?: string | null;
  receivedQty: number;
  remarkAny: string;
  bookName?: string | null;
}

export interface EmployeeItem {
  id: number;
  employeeNumber: string;
  employeeName: string;
  fathersName: string;
  contactNumber: string;
  emailId: string;
  designation: string;
  salaryPerMonth: string;
  jobType: string;
  isActive: boolean;
}

export interface EmployeeSalaryItem {
  id: number;
  employeeId: number;
  employeeName?: string | null;
  basicSalary: number;
  grossPay: number;
  paymentMode: string;
  remark: string;
  addedDate?: string | null;
}

export interface TelecallingItem {
  id: number;
  candidateName: string;
  qualification: string;
  courseOffered: string;
  contactNo: string;
  callingDate1?: string | null;
  response1?: string | null;
  counslerRemark?: string | null;
}

export interface SeminarItem {
  seminarId: number;
  seminarDate: string;
  schoolName: string;
  candidateName: string;
  contactNo: string;
  interestedIn: string;
  remark: string;
}

export interface LearnWithEarnItem {
  id: number;
  employeeId: string;
  nameOfCandidate: string;
  mobileNumber: string;
  emailId: string;
  state: string;
  remarks: string;
}

export interface PlacementItem {
  id: number;
  studentId?: number | null;
  candidateName?: string | null;
  rollNo?: string | null;
  companyName: string;
  workedInPost: string;
  salaryAnnum: number;
  remarkIfAny: string;
}

export interface ComplainQueryItem {
  id: number;
  complainQueryName: string;
  complainType: string;
  addedDate?: string | null;
  studentName?: string | null;
  franchiseName?: string | null;
}
