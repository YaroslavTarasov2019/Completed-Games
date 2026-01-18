export interface Task {
  id: number;
  testerId: number;
  projectId: number;
  taskText: string;
  createdAt: Date;
}