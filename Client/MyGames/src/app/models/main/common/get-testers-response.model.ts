import { Tester } from "./testers.model";

export interface GetTestersResponse {
  message: string;
  testers: Tester[];
}
