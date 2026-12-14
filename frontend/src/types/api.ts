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
