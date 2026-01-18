export interface BugReport {
  id: number;
  title: string;
  description: string;
  stepsToReproduce: string;
  severity: string;
  priority: string;
  status: 'New' | 'Open'| 'In Progress'| 'Fixed'| 'Testing' | 'Verified' | 'Closed' | 'Rejected' | 'Reopened' | string; // перечисли все возможные статусы
  createdAt: Date;
  projectId: number;
  testerId: number;
  developerId: number;
  fileId?: number;
}
