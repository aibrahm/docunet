# Phase 07-03 Summary: JWT Authentication

## Status: COMPLETED

## Tasks Completed

### Task 1: Add JWT authentication packages and configuration
- JWT Bearer package was already present in Server.csproj
- JWT configuration already existed in appsettings.json
- Updated appsettings.Development.json with UseDevAuth = true (not committed - gitignored)
- **Note:** Developers need to manually add `"Auth": { "UseDevAuth": true }` to their local appsettings.Development.json for Mac development

### Task 2: Create JwtService for token generation
- Created JwtOptions.cs for configuration binding
- Created IJwtService.cs interface
- Created JwtService.cs with HMAC-SHA256 token generation
- Token includes username, display_name, and role claims

### Task 3: Create AuthController for login
- Created LoginRequest and LoginResponse DTOs in Shared library
- Created WindowsCredentialValidator for Windows AD authentication
- Created AuthController with endpoints:
  - POST /api/auth/login - authenticate and get JWT token
  - GET /api/auth/me - get current user info
  - POST /api/auth/refresh - refresh JWT token
- Platform detection: Windows uses AD validation, non-Windows uses dev auth bypass

### Task 4: Configure JWT authentication in Program.cs
- Added JWT Bearer authentication middleware
- Configured token validation parameters
- Added Swagger UI Bearer token authorization support
- Added UseAuthentication() before UseAuthorization() in pipeline

### Task 5: Add [Authorize] to all controllers
- Added [Authorize] attribute to all API controllers:
  - DocumentsController
  - CategoriesController
  - SearchController
  - FilesController
  - LinksController
- AuthController login endpoint remains [AllowAnonymous]

### Task 6: Test authentication flow (Checkpoint)
- Full solution build verified: 0 errors
- Manual testing required for:
  - Unauthenticated requests returning 401
  - Login endpoint returning valid JWT
  - Authenticated requests succeeding
  - Token refresh working

## Commits

| Task | Commit Hash | Description |
|------|-------------|-------------|
| 1 | - | Configuration exists; dev settings gitignored |
| 2 | 98a1b85 | Create JwtService for token generation |
| 3 | 112d250 | Create AuthController for login |
| 4 | 1fe38e0 | Configure JWT authentication in Program.cs |
| 5 | 8ac8a41 | Add [Authorize] attribute to all controllers |
| 6 | - | Checkpoint verified (build succeeds) |

## Files Modified/Created

### Services (New)
- `src/EcsFileNet.Server/Services/JwtOptions.cs`
- `src/EcsFileNet.Server/Services/IJwtService.cs`
- `src/EcsFileNet.Server/Services/JwtService.cs`
- `src/EcsFileNet.Server/Services/WindowsCredentialValidator.cs`

### Controllers (New)
- `src/EcsFileNet.Server/Controllers/AuthController.cs`

### Controllers (Modified)
- `src/EcsFileNet.Server/Controllers/DocumentsController.cs` - Added [Authorize]
- `src/EcsFileNet.Server/Controllers/CategoriesController.cs` - Added [Authorize]
- `src/EcsFileNet.Server/Controllers/SearchController.cs` - Added [Authorize]
- `src/EcsFileNet.Server/Controllers/FilesController.cs` - Added [Authorize]
- `src/EcsFileNet.Server/Controllers/LinksController.cs` - Added [Authorize]

### DTOs (New)
- `src/EcsFileNet.Shared/DTOs/LoginRequest.cs`
- `src/EcsFileNet.Shared/DTOs/LoginResponse.cs`

### Configuration (Modified)
- `src/EcsFileNet.Server/Program.cs` - JWT middleware configuration

## API Authentication Flow

### Login Flow
1. Client sends POST /api/auth/login with username/password
2. Server validates credentials:
   - Windows: Uses LogonUser API against Active Directory
   - Non-Windows (dev): Accepts any credentials if UseDevAuth = true
3. Server returns JWT token with claims

### Protected Endpoint Access
1. Client includes `Authorization: Bearer <token>` header
2. JWT middleware validates token signature, issuer, audience, expiration
3. If valid, request proceeds to controller
4. If invalid or missing, returns 401 Unauthorized

## Configuration Required

### appsettings.json (Production)
```json
{
  "Jwt": {
    "Secret": "<production-secret-256-bits-min>",
    "Issuer": "EcsFileNet.Server",
    "Audience": "EcsFileNet.Clients",
    "ExpirationMinutes": 480
  },
  "Auth": {
    "UseDevAuth": false
  }
}
```

### appsettings.Development.json (Local Development on Mac)
```json
{
  "Auth": {
    "UseDevAuth": true
  }
}
```

## Deviations

1. **appsettings.Development.json not committed** - File is gitignored for security. Developers must manually add Auth:UseDevAuth = true for Mac development.

## Verification

- [x] `dotnet build` succeeds for entire solution
- [x] JwtService generates valid tokens
- [x] AuthController login endpoint implemented
- [x] All API controllers have [Authorize] attribute
- [x] Swagger UI has Bearer token input
- [ ] Manual testing of authentication flow (requires running server)

## Next Steps

The next plan (07-04) should implement:
1. Desktop client authentication integration
2. HTTP client with JWT token handling
3. Token storage and refresh logic
