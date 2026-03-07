---
phase: 02-authentication
plan: 01
status: complete
completed: 2026-03-06
commits:
  - d635a9f feat(02-01): add Identity packages, ApplicationUser model, update DbContext
  - 418a214 feat(02-01): configure Identity and cookie auth in Program.cs, create AuthController
  - d228188 feat(02-01): create Login page and protect the app shell
---

# 02-01 Summary: Identity, Cookie Auth & Login Page

## What was done

### Task 1: Identity packages, ApplicationUser, DbContext
- Added `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (9.0.0) to Server.csproj
- Created `ApplicationUser : IdentityUser` in `src/EcsFileNet.Server/Data/ApplicationUser.cs` with DisplayName, CreatedAt, IsActive fields
- Changed `EcsFileNetDbContext` to inherit from `IdentityDbContext<ApplicationUser>` (Identity tables auto-created via EnsureCreated)

### Task 2: Identity configuration and AuthController
- Configured Identity services in Program.cs with relaxed password policy (min 4 chars, no complexity requirements)
- Set up cookie auth: 8-hour expiry, sliding expiration, /login redirect, SameSite=Strict
- Added `UseAuthentication()` / `UseAuthorization()` middleware
- Added `AddCascadingAuthenticationState()` for Blazor auth support
- Created `AuthController` with:
  - `POST /api/auth/login` — form POST login (sets cookie, redirects)
  - `GET /api/auth/logout` — signs out and redirects to /login
  - `GET /api/auth/me` — returns current user info (username, displayName, roles)

### Task 3: Login page and app shell protection
- Created `Login.razor` as a static SSR page with HTML form POST to AuthController (avoids Blazor interactive + HttpContext issues)
- Created `AccessDenied.razor` page
- Updated `Routes.razor` to use `AuthorizeRouteView` — unauthenticated users redirected to /login
- Updated `MainLayout.razor` with header bar showing username and logout button
- Updated `NavMenu.razor` with username and logout link at bottom of sidebar
- Added `@using Microsoft.AspNetCore.Authorization` and `@using Microsoft.AspNetCore.Components.Authorization` to `_Imports.razor`

## Files modified
- `src/EcsFileNet.Server/EcsFileNet.Server.csproj`
- `src/EcsFileNet.Server/Data/ApplicationUser.cs` (new)
- `src/EcsFileNet.Server/Data/EcsFileNetDbContext.cs`
- `src/EcsFileNet.Server/Program.cs`
- `src/EcsFileNet.Server/Controllers/AuthController.cs` (new)
- `src/EcsFileNet.Server/Components/Pages/Login.razor` (new)
- `src/EcsFileNet.Server/Components/Pages/AccessDenied.razor` (new)
- `src/EcsFileNet.Server/Components/Layout/MainLayout.razor`
- `src/EcsFileNet.Server/Components/Layout/NavMenu.razor`
- `src/EcsFileNet.Server/Components/Routes.razor`
- `src/EcsFileNet.Server/Components/_Imports.razor`

## Notes
- Existing `ecsfilenet.db` must be deleted to get a clean schema with Identity tables (EnsureCreated does not add new tables to existing databases)
- No default admin user is seeded yet — that will be handled in plan 02-02 (roles & seeding)
- Login page renders its own full HTML (not inside MainLayout) to avoid showing the authenticated shell chrome
