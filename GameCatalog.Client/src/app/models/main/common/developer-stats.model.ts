import { bugsByPriority } from "./bugs-by-priority.model";
import { bugsBySeverity } from "./bugs-by-severity.model";

export interface DeveloperStats {
  assignedBugs: number;
  successfullyFixedBugs: number;
  averageFixTime: number;
  returnedForReworkPercent: number;
  bugsByPriority: bugsByPriority;
  bugsBySeverity: bugsBySeverity;
}