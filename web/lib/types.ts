// Mirrors TechnicalQuestions.Domain.Enums.Gender, serialized as a string by the API.
export type Gender = "Male" | "Female" | "Other";

export const GENDER_OPTIONS: Gender[] = ["Male", "Female", "Other"];

// The API's Country field accepts any string, but the web app only offers these four —
// the East African markets this app is scoped to.
export const COUNTRY_OPTIONS = ["Kenya", "Uganda", "Tanzania", "Rwanda"] as const;
export type Country = (typeof COUNTRY_OPTIONS)[number];

// Mirrors TechnicalQuestions.Application.DTOs.Customers.CustomerDto
export interface Customer {
  id: number;
  firstName: string;
  middleName: string | null;
  email: string;
  country: string;
  phone: string;
  gender: Gender;
  address: string | null;
  createdAt: string;
  updatedAt: string | null;
}

// Mirrors TechnicalQuestions.Application.Common.PagedResult<T>
export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
}

// Mirrors the RFC 7807 ProblemDetails shape returned by the API on error.
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  errors?: Record<string, string[]>;
}

export interface CustomerInput {
  firstName: string;
  middleName: string | null;
  email: string;
  country: string;
  phone: string;
  gender: Gender;
  address: string | null;
}
