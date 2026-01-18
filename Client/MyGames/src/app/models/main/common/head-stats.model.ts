import { bugsByPriority } from "./bugs-by-priority.model";
import { bugsBySeverity } from "./bugs-by-severity.model";

export interface HeadStats {
  foundBugs: number;
  closedBugs: number;
  bugsByPriority: bugsByPriority;
  bugsBySeverity: bugsBySeverity;
}





