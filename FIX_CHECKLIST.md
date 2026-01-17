# Fix Checklist - Quick Reference

## 🔴 Critical Fixes (Do First)

- [ ] **Fix .NET Framework Version**
  - [ ] Update `Presentation.API.csproj` - Change `net10.0` → `net9.0`
  - [ ] Update `Core.Application.csproj` - Change `net10.0` → `net9.0`
  - [ ] Update `Core.Domain.csproj` - Change `net10.0` → `net9.0`
  - [ ] Update `Infrastructure.csproj` - Change `net10.0` → `net9.0`
  - [ ] Rebuild solution

- [ ] **Fix Hardcoded Bucket Name**
  - [ ] File: `Presentation.API/Controllers/S3Controller.cs:89`
  - [ ] Change `"your-bucket"` → `bucketName`

- [ ] **Add Input Validation**
  - [ ] Add `[Required]` attribute to `key` parameters
  - [ ] Add validation for empty strings
  - [ ] Add key sanitization (prevent path traversal)

- [ ] **Fix Dockerfile Output Path**
  - [ ] File: `src/client-app/Dockerfile:16`
  - [ ] Change `dist/angular2026` → `dist/client-app`

- [ ] **Remove Duplicate Files**
  - [ ] Delete `src/client-app/src/app/app.ts`
  - [ ] Delete `src/client-app/src/app/app.html`
  - [ ] Delete `src/client-app/src/app/app.css`
  - [ ] Delete `src/client-app/src/app/app.spec.ts`
  - [ ] Delete `src/client-app/src/app/app-module.ts`
  - [ ] Delete `src/client-app/src/app/app-routing-module.ts`

## 🟡 High Priority Fixes

- [ ] **Add Global Error Handling**
  - [ ] Create `ExceptionHandlingMiddleware.cs`
  - [ ] Register in `Program.cs`
  - [ ] Create `ErrorResponse` DTO

- [ ] **Conditional Swagger**
  - [ ] Wrap Swagger setup in `if (app.Environment.IsDevelopment())`

- [ ] **Fix CORS Configuration**
  - [ ] Move CORS origins to `appsettings.json`
  - [ ] Add production origins
  - [ ] Use configuration-based setup

- [ ] **Add Health Checks**
  - [ ] Add health check package
  - [ ] Create S3 health check
  - [ ] Register and map endpoint

- [ ] **Add Unit Tests**
  - [ ] Test `S3QueryService`
  - [ ] Test `S3FileStorageService`
  - [ ] Test `S3Controller`
  - [ ] Test Angular services
  - [ ] Test Angular components

## 🟢 Medium Priority Improvements

- [ ] **Response Caching**
  - [ ] Add `[ResponseCache]` attributes
  - [ ] Configure cache profiles

- [ ] **Retry Logic**
  - [ ] Add Polly package
  - [ ] Configure retry policies
  - [ ] Apply to S3 operations

- [ ] **Compression**
  - [ ] Add response compression middleware
  - [ ] Configure compression options

- [ ] **API Versioning**
  - [ ] Add versioning package
  - [ ] Configure versioning
  - [ ] Update routes

- [ ] **HTTP Interceptors (Angular)**
  - [ ] Create error interceptor
  - [ ] Create loading interceptor
  - [ ] Register interceptors

- [ ] **Loading States**
  - [ ] Add loading signals to components
  - [ ] Update templates with loading UI

## 🔵 Low Priority Enhancements

- [ ] **Optimize Docker Builds**
  - [ ] Improve layer caching
  - [ ] Multi-stage optimization

- [ ] **Structured Logging**
  - [ ] Add Serilog
  - [ ] Configure structured logging
  - [ ] Add correlation IDs

- [ ] **Rate Limiting**
  - [ ] Add rate limiter middleware
  - [ ] Configure limits

- [ ] **Metrics & Monitoring**
  - [ ] Add Application Insights/Prometheus
  - [ ] Configure metrics collection

- [ ] **Bundle Optimization**
  - [ ] Analyze bundle size
  - [ ] Remove unused dependencies
  - [ ] Enable lazy loading

---

## Testing Checklist

After fixes, verify:
- [ ] Application builds successfully
- [ ] Application runs locally
- [ ] API endpoints work correctly
- [ ] Frontend loads and displays data
- [ ] Docker images build successfully
- [ ] Health check endpoint responds
- [ ] Swagger only shows in development
- [ ] Input validation works (test invalid inputs)
- [ ] Error handling works (test error scenarios)

---

## Notes

- Test each fix individually before moving to the next
- Commit fixes in logical groups
- Update documentation as you go
- Run full test suite after critical fixes
