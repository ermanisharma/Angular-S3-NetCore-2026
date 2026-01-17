/**
 * Feature Model
 * Represents a single Angular 21 feature with description, example, and learning resources.
 */
export interface Feature {
  id: number;
  title: string;
  description: string;
  example: string;
  resourceUrl: string;
  resourceLabel: string;
  icon: string;
}
