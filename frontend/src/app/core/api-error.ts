import { HttpErrorResponse } from '@angular/common/http';

interface ValidationProblem {
  errors?: Record<string, string[]>;
  detail?: string;
  title?: string;
}

export function getApiErrorMessage(error: unknown, fallback = 'Something went wrong.'): string {
  if (!(error instanceof HttpErrorResponse)) {
    return fallback;
  }

  const problem = error.error as ValidationProblem | null;
  const validationMessages = problem?.errors
    ? Object.values(problem.errors)
        .flat()
        .filter((message) => !!message)
    : [];

  if (validationMessages.length > 0) {
    return validationMessages.join(' ');
  }

  if (typeof problem?.detail === 'string' && problem.detail.trim().length > 0) {
    return problem.detail;
  }

  if (typeof problem?.title === 'string' && problem.title.trim().length > 0) {
    return problem.title;
  }

  if (typeof error.error === 'string' && error.error.trim().length > 0) {
    return error.error;
  }

  return fallback;
}
