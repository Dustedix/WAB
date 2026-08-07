export type ArrivalPurpose = 'Service' | 'Sales' | 'BodyRepair' | 'SparePart';

export type UserRole = 'Security' | 'ServiceAdvisor' | 'Foreman' | 'Admin';

export type TicketStatus = 
  | 'CheckedIn'
  | 'Inspected'
  | 'AssignedToStall'
  | 'InService'
  | 'PendingAdditionalApproval'
  | 'ServiceCompleted'
  | 'PreHandoverReady'
  | 'HandoverCompleted'
  | 'CheckedOut';

export interface User {
  userId: string;
  username: string;
  fullName: string;
  role: UserRole;
  branchId: number;
}

export interface Booking {
  sdmsBookingId: string;
  customerName: string;
  arrivalPurpose: ArrivalPurpose;
  licensePlate: string;
  bookingTime: string;
  categoryPassComm: 'Passenger' | 'Commercial'; // Pass-Comm Category
  customerPhone: string;
  vehicleModel: string;
  serviceType: string;
  isInspected: boolean;
}

export interface InspectionItem {
  id?: string;
  frameIndex: number;
  x: number;
  y: number;
  damageType: 'Scratch' | 'Dent' | 'Crack' | 'Paint';
  severity: 'Low' | 'Medium' | 'High';
  notes?: string;
}

export interface ExteriorTextNote {
  id: string;
  category: string;
  note: string;
}

export interface ServiceTicket {
  ticketId: string;
  ticketNo: string;
  queueNumber?: string;
  arrivalPurpose: ArrivalPurpose;
  sdmsBookingId?: string;
  licensePlate: string;
  customerName: string;
  customerPhone: string;
  vehicleModel: string;
  categoryPassComm?: 'Passenger' | 'Commercial';
  serviceType: string;
  status: TicketStatus;
  wabStep: number;
  
  customerComplaints?: string;
  damages: InspectionItem[];
  exteriorTextNotes: ExteriorTextNote[];

  stallName?: string;
  technicianName?: string;
  foremanRecommendation?: string;
  foremanExtraMinutes: number;
  saTargetFinishTime?: string;
  foremanEstimatedFinishTime?: string;
  isOverdueWithForemanExtension?: boolean;

  checkInTime: string;
  inspectionTime?: string;
  serviceStartTime?: string;
  serviceFinishTime?: string;
  checkOutTime?: string;
  customerSignatureUrl?: string;
}

export interface CheckInRequest {
  sdmsBookingId?: string;
  licensePlate: string;
  vehicleModel: string;
  serviceType: string;
  arrivalPurpose: ArrivalPurpose;
  categoryPassComm?: 'Passenger' | 'Commercial';
}

export interface ChangePurposeRequest {
  ticketId: string;
  newPurpose: ArrivalPurpose;
}

export interface SubmitWabRequest {
  ticketId: string;
  customerName: string;
  customerPhone: string;
  customerComplaints: string;
  damages: InspectionItem[];
  exteriorTextNotes: ExteriorTextNote[];
  customerSignatureUrl?: string;
}

export interface ForemanTrackingRequest {
  ticketId: string;
  stallName: string;
  technicianName: string;
  foremanRecommendation: string;
  addExtraMinutes: number;
}
