import { bugsByPriority } from "./bugs-by-priority.model";
import { bugsBySeverity } from "./bugs-by-severity.model";

export interface TesterStats {
  createdBugs: number;
  bugsByPriority: bugsByPriority;
  bugsBySeverity: bugsBySeverity;
}