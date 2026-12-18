import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import { ApiError } from '../models/api-error.model';
import { ProblemDetails } from '../models/problem-details.model';

export const apiErrorInterceptor: HttpInterceptorFn = (req, next) =>
  next(req).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse)) {
        return throwError(() => error);
      }

      const problem = isProblemDetails(error.error) ? error.error : null;
      const message = resolveErrorMessage(error, problem);
      return throwError(() => new ApiError(message, error.status, problem));
    }),
  );

function isProblemDetails(value: unknown): value is ProblemDetails {
  return typeof value === 'object' && value !== null;
}

function resolveErrorMessage(error: HttpErrorResponse, problem: ProblemDetails | null): string {
  if (problem?.errors) {
    const validationMessages = Object.values(problem.errors).flat().filter(Boolean);
    if (validationMessages.length > 0) {
      return validationMessages.join(' ');
    }
  }

  if (problem?.detail) {
    return problem.detail;
  }

  if (problem?.title) {
    return problem.title;
  }

  if (typeof error.error === 'string' && error.error.trim().length > 0) {
    return error.error;
  }

  if (error.status === 0) {
    return 'Unable to reach the API. Check that the backend is running.';
  }

  return error.message || 'An unexpected error occurred.';
}
