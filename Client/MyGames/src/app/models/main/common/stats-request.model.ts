type UserRole = 'DEVELOPER' | 'TESTER' | 'HEAD_DEVELOPER' | 'HEAD_TESTER' | 'no-user';

export interface StatsRequest {
  UserRole: UserRole;
  ProjectId: number;
  UserId: number;
}