import { UserShortData } from "./user-short-data.model";

export interface ProjectData {
  id: number,
  title: string,
  description: string,
  developers: UserShortData[],
  testers: UserShortData[],
  headDeveloper: UserShortData,
  headTester: UserShortData
}

