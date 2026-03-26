# DOCUNET

Government document management system for the Egyptian Commercial Service. Manages incoming, outgoing, and internal correspondence with formal workflows, barcode tracking, and role-based access control.

## What It Does

- **Incoming documents**: Register → barcode stamp → print page 1 → admin signs → re-scan → record action → deliver
- **Outgoing documents**: Draft → admin review → approve/reject → upload signed copy → send
- **Internal memos**: Same as outgoing

## Features

- Code 128 barcode generation and drag-and-drop PDF stamping
- PDF viewer with print, replace page, and barcode stamp
- Document search across reference numbers, subjects, barcodes, and organizations
- Filters by status, category, urgency, direction, and date range
- Topics (مواضيع) for cross-referencing correspondence
- Document linking: "Response To" and "References" relationships
- Urgency tracking with automatic deadline calculation (Normal 7d, Urgent 5d, Very Urgent 48h)
- Confidentiality levels: Public, Internal, Confidential, Secret, Top Secret
- Role-based access: Admin and Clerk roles
- Activity timeline with full audit trail
- Auto-backup of SQLite database on startup

## Tech Stack

- **Server**: ASP.NET Core 9 + Blazor Server
- **Database**: SQLite
- **PDF**: PDFSharp
- **Barcode**: ZXing.Net + SkiaSharp
- **CSS**: Tailwind CSS v4
- **Font**: Quano (brand), Inter (body), Plus Jakarta Sans (headings), IBM Plex Mono (data)

## Quick Start

```bash
cd src/EcsFileNet.Server
dotnet run
```

Open http://localhost:5050 — Login: `admin` / `admin`

## Deployment

See [DEPLOYMENT.md](DEPLOYMENT.md) for full production setup on Windows.

```bash
# Build for production
dotnet publish src/EcsFileNet.Server/EcsFileNet.Server.csproj -c Release -o ./publish

# Run
cd publish
dotnet EcsFileNet.Server.dll
```

Accessible from any device on the LAN at `http://SERVER_IP:5050`

## Architecture

```
src/
├── EcsFileNet.Server/     # Blazor web app + REST API
│   ├── Components/        # Razor pages and shared components
│   ├── Controllers/       # API endpoints
│   ├── Services/          # Business logic
│   ├── Data/              # EF Core DbContext
│   └── wwwroot/           # Static assets, PDF viewer JS
├── EcsFileNet.Shared/     # Models, DTOs, enums
└── EcsFileNet.Desktop/    # Avalonia desktop client (WIP)
```

## License

CC BY-NC-ND 4.0 — See [LICENSE](LICENSE)

Copyright (c) 2026 Abdel-Rahman Ibrahim. All rights reserved.

You may view and use this software for personal/educational purposes with attribution. Commercial use, redistribution, and derivative works require explicit written permission from the author.
