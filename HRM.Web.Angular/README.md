# HRM ERP System - Angular 6 Frontend

## Overview

Modern Single Page Application (SPA) built with Angular 6 for the HRM ERP System. This frontend provides a responsive, material design interface for managing human resources operations including employee management, attendance tracking, leave applications, and payroll processing.

## Technology Stack

| Technology           | Version | Purpose              |
| -------------------- | ------- | -------------------- |
| **Angular**          | 6.1.0   | Frontend framework   |
| **TypeScript**       | 2.9     | Programming language |
| **Angular Material** | 6.4.7   | UI component library |
| **RxJS**             | 6.2     | Reactive programming |
| **NgRx**             | 6.1     | State management     |
| **Angular CLI**      | 6.1.0   | Development tooling  |
| **Webpack**          | 4.16    | Module bundler       |
| **Karma + Jasmine**  | -       | Unit testing         |
| **Protractor**       | -       | E2E testing          |

## Features

### 1. Employee Management

- Employee listing with advanced search and filters
- Employee profile view and edit
- Organization hierarchy tree view
- Document upload and management
- Employee onboarding workflow

### 2. Attendance Management

- Real-time attendance dashboard
- Check-in/check-out interface
- Attendance reports with date range
- Attendance regularization requests
- Biometric device integration

### 3. Leave Management

- Leave application form with validation
- Leave approval workflow for managers
- Leave calendar with team visibility
- Leave balance display
- Leave history and reports

### 4. Payroll Management

- Payslip viewer with PDF download
- Salary structure display
- Tax calculations breakdown
- Payroll reports and analytics
- Payment history

### 5. Dashboard & Analytics

- Executive dashboard with KPI cards
- Interactive charts (Line, Bar, Pie, Donut)
- Real-time notifications
- Recent activities feed
- Quick action buttons

## Project Structure

```
HRM.Web.Angular/
├── src/
│   ├── app/
│   │   ├── core/                    # Singleton services, guards, interceptors
│   │   │   ├── auth/
│   │   │   │   ├── auth.guard.ts
│   │   │   │   ├── auth.service.ts
│   │   │   │   └── token.interceptor.ts
│   │   │   ├── http/
│   │   │   │   └── http.service.ts
│   │   │   └── services/
│   │   │       └── notification.service.ts
│   │   ├── shared/                  # Shared components, directives, pipes
│   │   │   ├── components/
│   │   │   │   ├── confirm-dialog/
│   │   │   │   ├── loading-spinner/
│   │   │   │   └── page-header/
│   │   │   ├── directives/
│   │   │   ├── pipes/
│   │   │   └── shared.module.ts
│   │   ├── modules/                 # Feature modules
│   │   │   ├── dashboard/
│   │   │   │   ├── components/
│   │   │   │   ├── dashboard.component.ts
│   │   │   │   ├── dashboard.module.ts
│   │   │   │   └── dashboard-routing.module.ts
│   │   │   ├── employees/
│   │   │   │   ├── components/
│   │   │   │   │   ├── employee-list/
│   │   │   │   │   ├── employee-detail/
│   │   │   │   │   ├── employee-form/
│   │   │   │   │   └── employee-search/
│   │   │   │   ├── services/
│   │   │   │   │   └── employee.service.ts
│   │   │   │   ├── models/
│   │   │   │   │   └── employee.model.ts
│   │   │   │   ├── employees.component.ts
│   │   │   │   ├── employees.module.ts
│   │   │   │   └── employees-routing.module.ts
│   │   │   ├── attendance/
│   │   │   ├── leave/
│   │   │   ├── payroll/
│   │   │   ├── performance/
│   │   │   └── reports/
│   │   ├── layout/                  # Layout components
│   │   │   ├── header/
│   │   │   ├── sidebar/
│   │   │   ├── footer/
│   │   │   └── main-layout/
│   │   ├── app.component.ts
│   │   ├── app.module.ts
│   │   └── app-routing.module.ts
│   ├── assets/
│   │   ├── images/
│   │   ├── icons/
│   │   └── i18n/                    # Internationalization files
│   ├── environments/
│   │   ├── environment.ts           # Development
│   │   └── environment.prod.ts      # Production
│   ├── styles/
│   │   ├── _variables.scss
│   │   ├── _mixins.scss
│   │   └── styles.scss
│   ├── index.html
│   ├── main.ts
│   └── polyfills.ts
├── angular.json
├── package.json
├── tsconfig.json
└── tslint.json
```

## Key Components

### Authentication Flow

```typescript
// auth.guard.ts
@Injectable()
export class AuthGuard implements CanActivate {
  canActivate(route: ActivatedRouteSnapshot): Observable<boolean> {
    return this.authService.isAuthenticated().pipe(
      map((isAuth) => {
        if (!isAuth) {
          this.router.navigate(["/login"]);
          return false;
        }
        return true;
      })
    );
  }
}

// token.interceptor.ts
@Injectable()
export class TokenInterceptor implements HttpInterceptor {
  intercept(
    req: HttpRequest<any>,
    next: HttpHandler
  ): Observable<HttpEvent<any>> {
    const token = this.authService.getToken();
    if (token) {
      const cloned = req.clone({
        headers: req.headers.set("Authorization", `Bearer ${token}`),
      });
      return next.handle(cloned);
    }
    return next.handle(req);
  }
}
```

### State Management (NgRx)

```typescript
// employee.actions.ts
export const loadEmployees = createAction("[Employee List] Load Employees");
export const loadEmployeesSuccess = createAction(
  "[Employee API] Load Employees Success",
  props<{ employees: Employee[] }>()
);
export const loadEmployeesFailure = createAction(
  "[Employee API] Load Employees Failure",
  props<{ error: any }>()
);

// employee.reducer.ts
export const employeeReducer = createReducer(
  initialState,
  on(loadEmployees, (state) => ({ ...state, loading: true })),
  on(loadEmployeesSuccess, (state, { employees }) => ({
    ...state,
    employees,
    loading: false,
  })),
  on(loadEmployeesFailure, (state, { error }) => ({
    ...state,
    error,
    loading: false,
  }))
);
```

## Responsive Design

### Breakpoints

```scss
// _variables.scss
$breakpoint-xs: 0;
$breakpoint-sm: 576px;
$breakpoint-md: 768px;
$breakpoint-lg: 992px;
$breakpoint-xl: 1200px;

// Material theme customization
$primary-color: #2196f3;
$accent-color: #ff4081;
$warn-color: #f44336;
```

## API Integration

### HTTP Service

```typescript
// http.service.ts
@Injectable()
export class HttpService {
  private baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  get<T>(endpoint: string): Observable<T> {
    return this.http
      .get<T>(`${this.baseUrl}/${endpoint}`)
      .pipe(catchError(this.handleError));
  }

  post<T>(endpoint: string, data: any): Observable<T> {
    return this.http
      .post<T>(`${this.baseUrl}/${endpoint}`, data)
      .pipe(catchError(this.handleError));
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = "An error occurred";
    if (error.error instanceof ErrorEvent) {
      errorMessage = error.error.message;
    } else {
      errorMessage = `Error Code: ${error.status}\nMessage: ${error.message}`;
    }
    return throwError(errorMessage);
  }
}
```

## Build & Deployment

### Development

```bash
# Install dependencies
npm install

# Run development server
ng serve --open

# Run with specific environment
ng serve --configuration=development
```

### Production Build

```bash
# Build for production
ng build --prod --aot --build-optimizer

# Output directory: dist/hrm-web-angular
```

### Docker Deployment

```dockerfile
# Dockerfile
FROM node:10-alpine as builder
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build -- --prod

FROM nginx:alpine
COPY --from=builder /app/dist/hrm-web-angular /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

## Testing

### Unit Tests

```bash
# Run unit tests
ng test

# Run with code coverage
ng test --code-coverage
```

### E2E Tests

```bash
# Run E2E tests
ng e2e
```

## Performance Optimizations

### Lazy Loading

```typescript
// app-routing.module.ts
const routes: Routes = [
  {
    path: "employees",
    loadChildren: () =>
      import("./modules/employees/employees.module").then(
        (m) => m.EmployeesModule
      ),
    canActivate: [AuthGuard],
  },
  {
    path: "attendance",
    loadChildren: () =>
      import("./modules/attendance/attendance.module").then(
        (m) => m.AttendanceModule
      ),
    canActivate: [AuthGuard],
  },
];
```

### OnPush Change Detection

```typescript
@Component({
  selector: "app-employee-list",
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `...`,
})
export class EmployeeListComponent {}
```

### TrackBy Function

```typescript
trackByEmployeeId(index: number, employee: Employee): number {
  return employee.id;
}
```

## Security Features

- **JWT Token Authentication**: Secure token-based authentication
- **Role-Based Guards**: Route protection based on user roles
- **XSS Protection**: Sanitization of user inputs
- **CSRF Protection**: Anti-forgery token implementation
- **Content Security Policy**: CSP headers configured in nginx

## Accessibility

- **ARIA Labels**: Proper ARIA attributes on interactive elements
- **Keyboard Navigation**: Full keyboard support
- **Screen Reader Support**: Compatible with major screen readers
- **Focus Management**: Proper focus handling in modals and forms
- **Color Contrast**: WCAG 2.0 Level AA compliant

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)
- IE 11 (with polyfills)

## Environment Configuration

### environment.ts (Development)

```typescript
export const environment = {
  production: false,
  apiUrl: "http://localhost:5000/api",
  wsUrl: "ws://localhost:5000",
  tokenKey: "hrm_token",
  refreshInterval: 300000, // 5 minutes
};
```

### environment.prod.ts (Production)

```typescript
export const environment = {
  production: true,
  apiUrl: "https://api.hrm.company.com/api",
  wsUrl: "wss://api.hrm.company.com",
  tokenKey: "hrm_token",
  refreshInterval: 300000,
};
```

## License

© 2018 Company Name. All rights reserved.
