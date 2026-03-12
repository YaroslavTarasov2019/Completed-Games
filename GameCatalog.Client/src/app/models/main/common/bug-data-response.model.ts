export interface BugDataResponse {
  id: number;
  title: string;
  description: string;
  stepsToReproduce: string;
  severity: string;
  priority: string;
  createdAt: Date;
  projectId: number;
  testerId: number;
  developerId?: number;
  fileId?: number;
}

