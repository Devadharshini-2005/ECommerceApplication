
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

import { environment } from '../../../environments/environment';
import { AuthService } from '../services/auth';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const apiBase = new URL(environment.apiBaseUrl);
  const requestUrl = new URL(req.url, apiBase);
  const apiPath = apiBase.pathname.replace(/\/$/, '');
  const isApiRequest = requestUrl.origin === apiBase.origin &&
    (requestUrl.pathname === apiPath ||
      requestUrl.pathname.startsWith(`${apiPath}/`));

  if (!isApiRequest) {
    return next(req);
  }

  const endpointPath = requestUrl.pathname.slice(apiPath.length);
  const isAuthRequest = /^\/Auth\/(?:login|register)\/?$/i.test(endpointPath);
  const storedToken = authService.getToken();
  const token = !isAuthRequest && authService.isLoggedIn()
    ? storedToken
    : null;

  if (token) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  if (!isAuthRequest && storedToken && !token) {
    authService.logout();
    redirectToLogin(router);
  }

  return next(req).pipe(
    catchError((error: unknown) => {
      if (
        error instanceof HttpErrorResponse &&
        error.status === 401 &&
        token
      ) {
        authService.logout();
        redirectToLogin(router);
      }

      return throwError(() => error);
    })
  );
};

function redirectToLogin(router: Router): void {
  const currentPath = router.url.split(/[?#]/)[0];
  if (currentPath !== '/login' && currentPath !== '/register') {
    void router.navigateByUrl('/login?sessionExpired=true');
  }
}
