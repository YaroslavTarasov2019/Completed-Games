export interface BugHistoryItem {
    id: number;
    bugId: number;
    changedBy: number;
    newValue: string;
    changedAt: Date;
}
