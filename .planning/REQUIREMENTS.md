# ECS FileNet — Document Management System Requirements

## 1. System Overview

ECS FileNet is a Document Management System (DMS) for the Egyptian Commercial Service (ECS). It manages government correspondence — incoming letters, outgoing responses, and internal memos — with full traceability, barcode tracking, and administrative oversight.

### 1.1 Deployment Architecture

```mermaid
graph TB
    subgraph "Government Office LAN"
        C1["Clerk PC 1<br/>(Browser)"] --> S
        C2["Clerk PC 2<br/>(Browser)"] --> S
        A["Admin PC<br/>(Browser)"] --> S
        subgraph "Server PC (Windows 8GB RAM)"
            S["ASP.NET Core +<br/>Blazor Server"]
            DB["SQLite DB<br/>(WAL mode)"]
            FS["File Storage<br/>/data/documents/"]
            S --> DB
            S --> FS
        end
    end

    style S fill:#4a9eff,color:#fff
    style DB fill:#ff9f43,color:#fff
    style FS fill:#ff9f43,color:#fff
```

- **Server:** Windows PC, 8GB RAM, Intel, shared workstation
- **Clients:** 3-4 concurrent users via browser (no installation)
- **Stack:** ASP.NET Core + Blazor Server + SQLite (WAL mode) + file storage
- **Language:** English UI, Arabic document reference numbers

### 1.2 SQLite Configuration

SQLite allows multiple readers but only one writer. With timeline logging + notification background service running alongside user operations, write contention is possible.

**Required settings:**

```sql
PRAGMA journal_mode=WAL;
```

EF Core connection string:

```
Data Source=ecsfilenet.db;Cache=Shared;
```

WAL mode allows concurrent reads during writes, eliminating "database is locked" errors for 3-4 users.

### 1.3 Update Mechanism

```mermaid
sequenceDiagram
    participant Dev as Developer (Canada)
    participant Host as Hosted URL (GitHub/S3)
    participant Server as Server PC (Egypt)

    Dev->>Dev: Build + sign package
    Dev->>Host: Push signed build + SHA256 manifest
    Note over Server: On startup / hourly check
    Server->>Host: Check for updates (HTTPS)
    Host-->>Server: New version available
    Server->>Server: Download package
    Server->>Server: Verify SHA256 checksum
    Server->>Server: Apply update + restart service
    Note over Server: All browser clients<br/>get new version instantly
```

**Security:** Updates are verified via SHA256 checksum before applying. The manifest file contains the expected hash. Without a valid checksum, the update is rejected.

Fallback: person on-site receives zip, runs `update.bat`.

### 1.4 Security Model

- Server runs as a **Windows service** under a dedicated user account
- Data folder (SQLite + documents) locked to service account via NTFS permissions
- Stops casual coworker access to files on disk
- Automated backups (see Section 12)

### 1.5 Authentication

- **ASP.NET Core Identity** with local login (username + password)
- Cookie-based authentication (no external identity providers)
- Admin creates user accounts through the app
- Session timeout: configurable (default 8 hours for a work shift)

---

## 2. Domain Model

### 2.1 Entity Relationship Diagram

```mermaid
erDiagram
    Document {
        guid Id PK
        long SequenceNumber "Auto-increment for barcode"
        string ReferenceNumber "0012/و/2026 — UNIQUE"
        string Barcode "ECS-2026-000152 — UNIQUE"
        string Subject
        string SenderName
        datetime ReceivedDate "Always today"
        enum DocumentDirection "Incoming/Outgoing/Internal"
        enum DocumentStatus "Registered/Draft/Approved/Sent/Rejected"
        enum UrgencyLevel "Normal/Urgent/VeryUrgent/Custom"
        int CustomDays "If urgency is Custom"
        enum ConfidentialityLevel "Public to TopSecret"
        datetime Deadline "Calculated from urgency, calendar days"
        string PreparedByDepartment "Outgoing only"
        string RecipientPersonName "Outgoing only"
        int RecipientOrgId FK "Outgoing only"
        guid ResponseToId FK "Single reply-to link"
        int PrimaryTopicId FK "Auto-assigned conversation thread"
        datetime CreatedAt
        string CreatedBy
    }

    Category {
        int Id PK
        string Name
        bool IsActive
    }

    SourceEntity {
        int Id PK
        string Name "Organization name"
        bool IsActive
    }

    Topic {
        int Id PK
        string Name
        string Description
        bool AutoCreated "True if system-generated"
        datetime CreatedAt
    }

    DocumentTopicTag {
        guid DocumentId FK
        int TopicId FK
    }

    TopicLink {
        int TopicId FK
        int LinkedTopicId FK
    }

    DocumentReference {
        int Id PK
        guid SourceDocumentId FK
        guid TargetDocumentId FK
    }

    TimelineEntry {
        int Id PK
        guid DocumentId FK
        enum EntryType
        string Content "Arabic or English"
        string OldValue "For status/metadata changes"
        string NewValue "For status/metadata changes"
        datetime CreatedAt
        string CreatedBy
    }

    Notification {
        int Id PK
        guid DocumentId FK
        int UserId FK
        enum Type "Overdue/Reminder/DueSoon"
        datetime DueDate
        bool IsRead
        datetime CreatedAt
    }

    User {
        int Id PK
        string Username
        string PasswordHash
        string DisplayName
        string Roles "Admin/Clerk or both"
        bool IsActive
    }

    Document ||--o{ Category : "belongs to"
    Document }o--|| SourceEntity : "sender org (incoming)"
    Document }o--o| SourceEntity : "recipient org (outgoing)"
    Document }o--o| Document : "response to"
    Document }o--|| Topic : "primary topic (conversation)"
    Document ||--|{ DocumentTopicTag : "additional tags"
    Topic ||--|{ DocumentTopicTag : "tagged documents"
    Topic ||--|{ TopicLink : "linked to"
    Document ||--|{ DocumentReference : "references"
    Document ||--|{ TimelineEntry : "has timeline"
    Document ||--|{ Notification : "has notifications"
    User ||--|{ Notification : "receives"
```

### 2.2 Reference Number Format

Government correspondence requires year-scoped sequential numbering:

```
Incoming:  ####/و/YYYY    e.g., 0012/و/2026
Outgoing:  ####/ص/YYYY    e.g., 0008/ص/2026
```

- Sequence resets every calendar year
- Separate counter per direction (incoming vs outgoing)
- Padded to 4 digits (expandable)
- **UNIQUE constraint** on ReferenceNumber

### 2.3 Barcode Format

```
ECS-{Year}-{SequenceNumber}    e.g., ECS-2026-000152
```

- SequenceNumber is a global auto-increment (not tied to direction)
- Stored as `long` on the Document for clean barcode values
- **UNIQUE constraint** on Barcode
- Encoded as Code 128 for scanning

### 2.4 Deadline Calculation

**Deadlines use calendar days** (not business days).

| Urgency | Deadline |
|---------|----------|
| Normal | ReceivedDate + 7 calendar days |
| Urgent | ReceivedDate + 5 calendar days |
| VeryUrgent | ReceivedDate + 48 hours |
| Custom | ReceivedDate + N calendar days (clerk enters N) |

### 2.5 Enumerations

```mermaid
classDiagram
    class DocumentDirection {
        Incoming
        Outgoing
        Internal
    }

    class DocumentStatus {
        Registered "(incoming — terminal)"
        Draft "(outgoing initial)"
        Approved "(admin approved)"
        Rejected "(admin rejected)"
        Sent "(finalized outgoing — terminal)"
    }

    class UrgencyLevel {
        Normal "7 calendar days"
        Urgent "5 calendar days"
        VeryUrgent "48 hours"
        Custom "clerk enters days"
    }

    class ConfidentialityLevel {
        Public
        Internal
        Confidential
        Secret
        TopSecret
    }

    class TimelineEntryType {
        Created
        BarcodeStamped
        PagePrinted
        AdminAction
        StatusChanged
        PageReplaced
        FileScanUploaded
        ReminderSet
        LinkedDocument
        MetadataEdited
    }
```

---

## 3. User Roles & Permissions

### 3.1 Role Matrix

| Action | Admin | Clerk |
|--------|-------|-------|
| Register incoming document | Yes | Yes |
| Log outgoing draft | Yes | Yes |
| Place barcode / print | Yes | Yes |
| Upload scanned pages | Yes | Yes |
| Record admin action (type instructions) | Yes | Yes |
| Set reminders (own or on behalf) | Yes | Yes |
| Search documents | Yes | Yes |
| Approve/reject drafts | **Yes** | No |
| Modify documents after approval | **Yes** | No |
| Delete documents | **Yes** | No |
| Manage categories | **Yes** | No |
| Manage organizations | **Yes** | No |
| Manage topics | **Yes** | No |
| Manage user accounts | **Yes** | No |
| Generate reports | **Yes** | No |
| Export reports (PDF/Excel) | **Yes** | No |

A user can hold **both** Admin and Clerk roles.

### 3.2 Confidentiality Access Control

| Level | Who Can View |
|-------|-------------|
| Public | All authenticated users |
| Internal | All authenticated users (ECS staff) |
| Confidential | Admin + explicitly authorized clerks |
| Secret | Admin only |
| TopSecret | Admin + explicit per-document permission |

Confidentiality filtering is enforced **server-side** on all document queries. Documents a user cannot access do not appear in search results, lists, or topic timelines.

---

## 4. Business Flows

### 4.1 Incoming Document Flow — Overview

```mermaid
flowchart LR
    A["Letter Arrives<br/>(email/paper)"] --> B["Clerk Registers<br/>in App"]
    B --> C["Clerk Places<br/>Barcode on Page 1"]
    C --> D["Clerk Prints<br/>Page 1"]
    D --> E["Admin Reviews<br/>& Signs<br/>(physical)"]
    E --> F["Clerk Re-scans<br/>Page 1"]
    F --> G["Clerk Records<br/>Admin's Action"]
    G --> H["Clerk Reprints<br/>& Delivers<br/>Hard Copy"]

    style A fill:#e74c3c,color:#fff
    style B fill:#3498db,color:#fff
    style C fill:#3498db,color:#fff
    style D fill:#3498db,color:#fff
    style E fill:#f39c12,color:#fff
    style F fill:#3498db,color:#fff
    style G fill:#3498db,color:#fff
    style H fill:#2ecc71,color:#fff
```

#### Sequence Diagram: Register Incoming Document

```mermaid
sequenceDiagram
    actor Clerk
    participant UI as Browser / Blazor UI
    participant API as ASP.NET Core Server
    participant DB as SQLite + File Storage

    Clerk->>UI: Fill form + select PDF file
    Note over UI: Subject, Organization, Sender,<br/>Category, Urgency, Confidentiality,<br/>Response To, References

    UI->>API: POST /api/documents<br/>{subject, orgId, sender, categoryId,<br/>urgency, confidentiality, responseToId, referenceIds[]}

    API->>API: Generate reference number (0012/و/2026)
    API->>API: Generate barcode (ECS-2026-000152)
    API->>API: Calculate deadline (calendar days)
    API->>DB: Insert Document record

    alt No ResponseTo (new conversation)
        API->>DB: Auto-create Topic (name = subject, autoCreated = true)
        API->>DB: Set Document.PrimaryTopicId
    else Has ResponseTo (reply to existing)
        API->>DB: Walk ResponseTo chain to find PrimaryTopic
        API->>DB: Set Document.PrimaryTopicId = parent's topic
    end

    API->>DB: Insert DocumentReference records (if any)
    API->>DB: Insert DocumentTopicTag records (additional tags)
    API->>DB: Insert TimelineEntry: type=Created
    API-->>UI: 201 Created {document}

    UI->>API: POST /api/documents/{id}/file<br/>(multipart PDF upload)
    API->>DB: Store PDF to /data/documents/2026/{id}_v1.pdf
    API-->>UI: 200 OK

    UI->>Clerk: Show barcode placement editor<br/>(page 1 preview via PDF.js + draggable barcode)
    Clerk->>UI: Drag barcode to empty spot on page 1
    UI->>API: POST /api/documents/{id}/stamp-barcode<br/>{x, y, page: 1}
    API->>API: Overlay barcode image on page 1 of PDF
    API->>DB: Save as new version {id}_v2.pdf
    API->>DB: TimelineEntry: type=BarcodeStamped
    API-->>UI: 200 OK

    Clerk->>UI: Click "Print Page 1"
    UI->>API: GET /api/documents/{id}/page/1
    API-->>UI: Single-page PDF
    UI->>Clerk: Browser print / direct print
    API->>DB: TimelineEntry: type=PagePrinted

    Note over Clerk: Gives printed page to Admin
```

#### Sequence Diagram: Re-scan + Record Action

```mermaid
sequenceDiagram
    actor Admin
    actor Clerk
    participant UI as Browser / Blazor UI
    participant API as ASP.NET Core Server
    participant DB as SQLite + File Storage

    Admin->>Clerk: Returns signed/annotated page 1 (physical)

    Clerk->>UI: Upload scanned page 1
    UI->>API: POST /api/documents/{id}/replace-page<br/>{pageNumber: 1, file: scanned-page.pdf}
    API->>API: Replace page 1 in PDF using PDFSharp
    API->>DB: Save as new version {id}_v3.pdf
    API->>DB: TimelineEntry: type=PageReplaced
    API-->>UI: 200 OK

    Clerk->>UI: Type admin's instruction text<br/>(Arabic or English)
    UI->>API: POST /api/documents/{id}/timeline<br/>{type: AdminAction, content: "ارسال لإدارة الشؤون القانونية"}
    API->>DB: Insert TimelineEntry
    API-->>UI: 200 OK

    Clerk->>UI: Click "Print Page 1"
    UI->>API: GET /api/documents/{id}/page/1
    API-->>UI: Updated page 1 PDF
    UI->>Clerk: Print dialog

    Note over Clerk: Delivers printed hard copy<br/>to concerned person/department
```

### 4.2 Outgoing Document Flow — Overview

```mermaid
flowchart LR
    A["Admin Instructs:<br/>'Prepare Response'"] --> B["Clerk Logs<br/>Draft<br/>(metadata only)"]
    B --> C["Admin Reviews<br/>& Approves"]
    C --> D["Clerk Scans<br/>Signed Letter"]
    D --> E["Clerk Adds<br/>Recipient +<br/>Urgency"]
    E --> F["Clerk Places<br/>Barcode"]
    F --> G["Mark as<br/>SENT"]
    G --> H["Print & Deliver<br/>Hard Copy"]

    style A fill:#e74c3c,color:#fff
    style B fill:#3498db,color:#fff
    style C fill:#f39c12,color:#fff
    style D fill:#3498db,color:#fff
    style E fill:#3498db,color:#fff
    style F fill:#3498db,color:#fff
    style G fill:#2ecc71,color:#fff
    style H fill:#2ecc71,color:#fff
```

#### Sequence Diagram: Full Outgoing Document Lifecycle

```mermaid
sequenceDiagram
    actor Clerk
    actor Admin
    participant UI as Browser / Blazor UI
    participant API as ASP.NET Core Server
    participant DB as SQLite + File Storage

    Note over Clerk,DB: STEP 1: LOG DRAFT (Clerk)

    Clerk->>UI: Fill draft form<br/>(subject, department, category,<br/>confidentiality, replyTo, references)
    Note over UI: NO file upload at this stage

    UI->>API: POST /api/documents<br/>{direction: Outgoing, status: Draft,<br/>subject, preparedByDept, categoryId,<br/>confidentiality, responseToId, referenceIds[]}
    API->>API: Generate reference number (0008/ص/2026)
    API->>API: Generate barcode (ECS-2026-000153)

    alt Has ResponseTo
        API->>DB: Set PrimaryTopicId from parent document
    else New conversation
        API->>DB: Auto-create Topic + set PrimaryTopicId
    end

    API->>DB: Insert Document (status: Draft)
    API->>DB: TimelineEntry: type=Created, content="Draft created"
    API-->>UI: 201 Created

    Note over Clerk,DB: STEP 2: APPROVE (Admin)

    Admin->>UI: Open draft, click "Approve"
    UI->>API: POST /api/documents/{id}/approve
    API->>API: Verify user has Admin role
    API->>DB: Update status: Draft -> Approved
    API->>DB: TimelineEntry: type=StatusChanged,<br/>oldValue=Draft, newValue=Approved
    API-->>UI: 200 OK

    Note over Clerk,DB: STEP 3: FINALIZE & SEND (Clerk)

    Clerk->>UI: Upload signed letter scan
    UI->>API: POST /api/documents/{id}/file<br/>(multipart PDF)
    API->>DB: Store file as {id}_v1.pdf
    API-->>UI: 200 OK

    Clerk->>UI: Add recipient org + person + urgency
    UI->>API: PUT /api/documents/{id}<br/>{recipientOrgId, recipientName, urgency}
    API->>DB: Update document + TimelineEntry: type=MetadataEdited
    API-->>UI: 200 OK

    Clerk->>UI: Drag barcode onto page 1
    UI->>API: POST /api/documents/{id}/stamp-barcode<br/>{x, y, page: 1}
    API->>API: Overlay barcode on PDF
    API->>DB: Save as {id}_v2.pdf + TimelineEntry
    API-->>UI: 200 OK

    Clerk->>UI: Click "Mark as Sent"
    UI->>API: POST /api/documents/{id}/send
    API->>DB: Status: Approved -> Sent
    API->>DB: TimelineEntry: type=StatusChanged,<br/>oldValue=Approved, newValue=Sent
    API-->>UI: 200 OK

    Clerk->>UI: Print page 1 & deliver
```

### 4.3 Topic (موضوع) Auto-Threading

```mermaid
sequenceDiagram
    participant System
    participant DB as Database

    Note over System,DB: Letter A arrives (new conversation)
    System->>DB: Create Document A<br/>Subject: "Budget Proposal 2025"<br/>ResponseTo: null
    System->>DB: Auto-create Topic: "Budget Proposal 2025"<br/>autoCreated = true
    System->>DB: Set A.PrimaryTopicId = new Topic

    Note over System,DB: Outgoing Draft B responds to Letter A
    System->>DB: Create Document B<br/>ResponseTo: Document A
    System->>DB: Set B.PrimaryTopicId = A.PrimaryTopicId

    Note over System,DB: Draft B gets approved and sent

    Note over System,DB: Incoming Letter C replies to sent Document B
    System->>DB: Create Document C<br/>ResponseTo: Document B
    System->>DB: Walk chain: C -> B -> A -> Topic
    System->>DB: Set C.PrimaryTopicId = same Topic

    Note over System,DB: Clerk manually tags Letter A to additional topic
    System->>DB: Insert DocumentTopicTag (A, "Ministry of Trade Relations")
    Note over System,DB: A.PrimaryTopicId unchanged (still "Budget Proposal 2025")<br/>Additional tag is separate classification

    Note over System,DB: Topic "Budget Proposal 2025" timeline shows:<br/>Mar 1: Letter A received (Incoming)<br/>Mar 3: Draft B logged (Outgoing)<br/>Mar 4: Draft B approved<br/>Mar 5: Draft B sent<br/>Mar 10: Letter C received (Incoming)
```

**Key distinction:**
- `PrimaryTopicId` = the conversation thread (1 per document, auto-assigned)
- `DocumentTopicTag` = additional classification tags (many per document, manual)

### 4.4 Notification & Deadline Flow

```mermaid
flowchart TB
    subgraph "Document Registration"
        REG["Document Registered<br/>Urgency: Urgent (5 days)<br/>Received: March 6<br/>Deadline: March 11"]
    end

    REG --> CALC["System calculates deadline<br/>(calendar days)"]
    CALC --> CHECK{"Hourly background check"}

    CHECK -->|"Day 1-3"| OK["No alert"]
    CHECK -->|"Day 4<br/>(1 day left)"| WARN["DueSoon Notification"]
    CHECK -->|"Day 5<br/>(deadline day)"| URG["DueSoon Notification<br/>(critical)"]
    CHECK -->|"Day 6+<br/>(overdue)"| OVER["Overdue Notification"]

    WARN --> DASH["Admin Dashboard"]
    URG --> DASH
    OVER --> DASH

    subgraph "Manual Reminders"
        ADMIN_REM["Admin sets reminder:<br/>'Follow up March 15'"]
        CLERK_REM["Clerk sets on behalf:<br/>'Remind admin March 20'"]
    end

    ADMIN_REM --> DASH
    CLERK_REM --> DASH

    style OVER fill:#e74c3c,color:#fff
    style URG fill:#f39c12,color:#fff
    style WARN fill:#f1c40f,color:#000
    style OK fill:#2ecc71,color:#fff
```

```mermaid
sequenceDiagram
    participant BG as DeadlineCheckService<br/>(IHostedService)
    participant DB as Database
    participant Dash as Admin Dashboard

    loop Every hour
        BG->>DB: Query documents where<br/>Deadline < now AND status NOT IN (Sent)
        DB-->>BG: List of overdue documents
        BG->>DB: Upsert Notification records<br/>(type: Overdue, deduplicated)
    end

    loop Every hour
        BG->>DB: Query documents where<br/>Deadline BETWEEN now AND now+24h
        DB-->>BG: List of due-soon documents
        BG->>DB: Upsert Notification records<br/>(type: DueSoon)
    end

    Dash->>DB: GET /api/dashboard/alerts
    DB-->>Dash: Overdue (3), Due Soon (2), Reminders (1)
```

---

## 5. State Machines

### 5.1 Incoming Document States

```mermaid
stateDiagram-v2
    [*] --> Registered : Clerk creates

    note right of Registered
        Incoming documents stay Registered.
        All activity tracked via Timeline,
        not status changes.
    end note
```

### 5.2 Outgoing Document States

```mermaid
stateDiagram-v2
    [*] --> Draft : Clerk logs draft
    Draft --> Approved : Admin approves
    Draft --> Rejected : Admin rejects (with reason)
    Rejected --> Draft : Clerk revises
    Approved --> Sent : Clerk scans + finalizes
```

### 5.3 Valid State Transitions

| From | To | Who | Action |
|------|----|-----|--------|
| Draft | Approved | Admin | Approve draft |
| Draft | Rejected | Admin | Reject draft (with reason) |
| Rejected | Draft | Clerk | Revise and resubmit |
| Approved | Sent | Clerk | Scan final letter + finalize |

---

## 6. UI Pages & Navigation

### 6.1 Site Map

```mermaid
graph TB
    NAV["Sidebar Navigation"]
    NAV --> DASH["Dashboard<br/>Overview, alerts, stats"]
    NAV --> DOCS["Documents<br/>List + filters + search"]
    NAV --> TOPICS["Topics مواضيع<br/>List + timelines"]
    NAV --> REPORTS["Reports<br/>Filterable generator"]
    NAV --> ADMIN["Admin Section"]

    ADMIN --> CAT["Categories<br/>Manage types"]
    ADMIN --> ORG["Organizations<br/>Manage entities"]
    ADMIN --> TOP_MGT["Topics<br/>Create/edit"]
    ADMIN --> USERS["Users<br/>Manage accounts"]

    DOCS --> DOC_NEW["New Incoming"]
    DOCS --> DOC_OUT["New Outgoing Draft"]
    DOCS --> DOC_DETAIL["Document Detail<br/>PDF.js viewer + metadata +<br/>timeline + actions"]

    style DASH fill:#3498db,color:#fff
    style DOCS fill:#3498db,color:#fff
    style TOPICS fill:#3498db,color:#fff
    style REPORTS fill:#3498db,color:#fff
    style ADMIN fill:#f39c12,color:#fff
```

### 6.2 Document Viewer

Documents are rendered inline using **PDF.js** — no download required. The viewer supports:

- Page navigation
- Zoom
- Barcode drag-and-drop overlay (during stamp step)
- Single-page extraction for printing

### 6.3 Global Search

Available from any page. Searches across:

| Field | Type |
|-------|------|
| Reference number | Exact or partial match |
| Barcode | Exact or partial match |
| Subject | Full-text search |
| Organization | Filter |
| Sender name | Full-text search |
| Topic name | Filter |
| Date range | From / to |
| Direction | Incoming / Outgoing / Internal / All |
| Status | Filter |
| Confidentiality | Filter (respects access control) |

### 6.4 Document Detail Page Layout

```mermaid
graph TB
    subgraph "Document Detail Page"
        subgraph "Left Panel"
            PDF["PDF.js Viewer<br/>(inline preview, no download needed)<br/>with barcode overlay if stamped"]
        end
        subgraph "Right Panel"
            META["Metadata<br/>Status | Category | Org<br/>Urgency | Confidentiality<br/>Deadline | Response To<br/>References | Topics"]
            ACTIONS["Actions Menu<br/>Place Barcode | Print Page 1<br/>Replace Page 1 | Record Action<br/>Set Reminder | Link Document<br/>Approve / Reject (admin)"]
        end
        subgraph "Bottom Panel"
            TIMELINE["Timeline<br/>Chronological list of all events<br/>with OldValue/NewValue for changes"]
        end
    end
```

---

## 7. New Document Forms

### 7.1 Incoming Document Form

| Field | Type | Required | Notes |
|-------|------|----------|-------|
| File | PDF upload (browse) | Yes | Letter + attachments in one file |
| Subject | Text input | Yes | |
| Organization | Dropdown (admin-managed) | Yes | Ministry, company, SCZONE, etc. |
| Sender Name | Text input | Yes | Person who sent the letter |
| Category | Dropdown (admin-defined) | Yes | Letter, memo, decree, etc. |
| Urgency | Dropdown (default: Normal) | Yes | Normal / Urgent / Very Urgent / Custom |
| Custom Days | Number input | If Custom | Only shown when urgency = Custom |
| Confidentiality | Dropdown (default: Public) | Yes | Public / Internal / Confidential / Secret / Top Secret |
| Response To | Search + link (single) | No | If replying to an outgoing letter |
| References | Search + link (multiple) | No | Related documents |
| Additional Topics | Multi-select | No | Tag to existing topics beyond auto-created one |

**Auto-generated:** Reference number (0012/و/2026), barcode (ECS-2026-000152), date of receipt (today).
**Auto-created:** Primary Topic from subject (if new conversation) or inherits from parent (if reply).

### 7.2 Outgoing Document Form (Draft)

| Field | Type | Required | Notes |
|-------|------|----------|-------|
| Subject | Text input | Yes | |
| Prepared By | Text / Dropdown | Yes | Which department prepared it |
| Category | Dropdown | Yes | |
| Confidentiality | Dropdown | Yes | |
| Response To | Search + link (single) | No | The incoming letter this responds to |
| References | Search + link (multiple) | No | Other related documents |
| Additional Topics | Multi-select | No | |

**No file upload** — draft is metadata only.
**Auto-generated:** Reference number (0008/ص/2026), barcode, date (today).

### 7.3 Finalize Outgoing (after approval)

| Field | Type | Required | Notes |
|-------|------|----------|-------|
| File | PDF upload | Yes | Scan of final signed letter |
| Recipient Organization | Dropdown | Yes | Same admin-managed org list |
| Recipient Person Name | Text input | No | |
| Urgency | Dropdown | Yes | |

---

## 8. API Endpoints

### 8.1 Documents

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/documents` | Create document (incoming or outgoing draft) | Clerk+ |
| GET | `/api/documents` | List documents (with filters + search) | Clerk+ |
| GET | `/api/documents/{id}` | Get document detail | Clerk+ |
| PUT | `/api/documents/{id}` | Update document metadata | Clerk+ |
| DELETE | `/api/documents/{id}` | Delete document | Admin |
| POST | `/api/documents/{id}/file` | Upload document file | Clerk+ |
| GET | `/api/documents/{id}/page/{num}` | Get single page as PDF | Clerk+ |
| POST | `/api/documents/{id}/replace-page` | Replace a specific page (via PDFSharp) | Clerk+ |
| POST | `/api/documents/{id}/stamp-barcode` | Overlay barcode at {x, y} position | Clerk+ |
| POST | `/api/documents/{id}/approve` | Approve draft | Admin |
| POST | `/api/documents/{id}/reject` | Reject draft (with reason) | Admin |
| POST | `/api/documents/{id}/send` | Mark as sent | Clerk+ |
| GET | `/api/documents/{id}/timeline` | Get timeline entries | Clerk+ |
| POST | `/api/documents/{id}/timeline` | Add timeline entry (admin action, etc.) | Clerk+ |
| GET | `/api/documents/search` | Global search (ref, barcode, subject, org, date, etc.) | Clerk+ |

All document endpoints enforce **confidentiality access control** server-side.

### 8.2 Topics

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/topics` | Create topic manually | Admin |
| GET | `/api/topics` | List all topics | Clerk+ |
| GET | `/api/topics/{id}` | Get topic with document timeline | Clerk+ |
| PUT | `/api/topics/{id}` | Update topic | Admin |
| DELETE | `/api/topics/{id}` | Delete topic | Admin |
| POST | `/api/topics/{id}/link` | Link two topics together | Admin |
| POST | `/api/documents/{id}/topics` | Tag document to additional topic | Clerk+ |
| DELETE | `/api/documents/{id}/topics/{topicId}` | Remove topic tag | Clerk+ |

### 8.3 Notifications & Reminders

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/notifications` | Get current user's notifications | Clerk+ |
| POST | `/api/notifications/{id}/read` | Mark as read | Clerk+ |
| POST | `/api/documents/{id}/reminder` | Set reminder on document | Clerk+ |
| GET | `/api/dashboard/alerts` | Get overdue + due-soon + reminders | Clerk+ |

### 8.4 Reports

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/reports/documents` | Filtered document report | Admin |
| GET | `/api/reports/documents/export` | Export as Excel (.xlsx) | Admin |
| GET | `/api/reports/overdue` | Overdue documents report | Admin |
| GET | `/api/reports/overdue/export` | Export overdue as Excel | Admin |
| GET | `/api/reports/summary` | Summary statistics | Admin |

### 8.5 Admin Management

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| CRUD | `/api/categories` | Manage document categories | Admin |
| CRUD | `/api/organizations` | Manage source entities / orgs | Admin |
| CRUD | `/api/users` | Manage user accounts + roles | Admin |
| POST | `/api/auth/login` | Login (username + password) | Public |
| POST | `/api/auth/logout` | Logout | Clerk+ |

---

## 9. File Storage Strategy

### 9.1 Directory Structure

```
/data
    /documents
        /2026
            {documentId}_v1.pdf        ← original upload
            {documentId}_v2.pdf        ← after barcode stamp
            {documentId}_v3.pdf        ← after page replacement
    /backups
        2026-03-06_ecsfilenet.db       ← daily DB backup
        2026-03-06_documents.zip       ← daily file backup
```

### 9.2 Versioning

Every destructive PDF operation creates a **new version file**:

| Operation | Result |
|-----------|--------|
| Initial upload | `{id}_v1.pdf` |
| Barcode stamp | `{id}_v2.pdf` |
| Page replacement | `{id}_v3.pdf` |

The Document record tracks `CurrentVersion` (int). The active file is always `{id}_v{CurrentVersion}.pdf`. Previous versions are retained for audit purposes.

### 9.3 PDF Manipulation

Library: **PDFSharp** (open source, .NET native, supports page-level operations).

Required operations:
- Extract single page → for printing
- Replace page in existing PDF → for admin re-scan
- Overlay image on page → for barcode stamping

PDFSharp supports all three without iText licensing concerns.

---

## 10. Background Services (IHostedService)

| Service | Interval | Purpose |
|---------|----------|---------|
| `DeadlineCheckService` | Every hour | Detect overdue + due-soon documents, create Notification records |
| `BackupService` | Daily (configurable) | Backup SQLite DB + document files |
| `UpdateCheckerService` | On startup + daily | Check hosted URL for new version, download + verify + apply |

---

## 11. Report Exports

Reports support two export formats:

| Format | Library | Use Case |
|--------|---------|----------|
| **Excel (.xlsx)** | ClosedXML or EPPlus | Primary — government offices prefer spreadsheets |
| **PDF** | QuestPDF | Secondary — for formal printed reports |

Default filter options on all reports:
- Date range (from / to)
- Direction (incoming / outgoing / internal / all)
- Organization
- Category
- Urgency level
- Confidentiality level
- Topic (موضوع)
- Status
- Overdue only (toggle)
- Keyword search (subject)

---

## 12. Backup Strategy

- **Frequency:** Daily automated backup
- **Retention:** 30 days (older backups auto-deleted)
- **Contents:** SQLite database file + all document PDFs
- **Location:** `/data/backups/` on server

```
/data/backups/
    2026-03-06_ecsfilenet.db
    2026-03-06_documents.zip
    2026-03-05_ecsfilenet.db
    2026-03-05_documents.zip
    ...
```

Backup runs via `BackupService` (IHostedService) at a configurable time (default: 2:00 AM).

---

## 13. Codebase Migration Plan

### 13.1 What STAYS (server-side)
- ASP.NET Core backend structure
- SQLite database + EF Core
- Most services (DocumentService, BarcodeService, DeadlineService, etc.)
- File storage logic
- Authentication framework (switched to ASP.NET Identity)

### 13.2 What CHANGES (server-side)
- Add Topic model + DocumentTopicTag junction table
- Add TimelineEntry model (with OldValue/NewValue)
- Add Notification model
- Add User model with ASP.NET Identity
- Add ResponseToId + PrimaryTopicId fields to Document
- Add SequenceNumber (long) to Document for barcode
- Add CustomDays field to Document
- Add RecipientOrgId + RecipientPersonName to Document
- Add PreparedByDepartment to Document
- Change UrgencyLevel enum: rename Immediate → VeryUrgent, add Custom
- Change ConfidentialityLevel enum: add Internal between Public and Confidential
- Change ReferenceNumber format to include year (####/و/YYYY)
- New endpoints: stamp-barcode, replace-page, approve, reject, send, timeline, topics, search, export
- Role enforcement on admin-only endpoints
- Confidentiality-based query filtering
- SQLite WAL mode
- Add Blazor Server pages (replaces Avalonia)
- Add PDFSharp for PDF manipulation
- Add PDF.js for inline document viewing
- Add ClosedXML for Excel export

### 13.3 What's REMOVED
- Entire `EcsFileNet.Desktop` project (Avalonia UI)
- OCR pipeline (tabled: OcrRegionEditor, PaddleOCR, OcrController, OcrBackgroundService)
- OcrRegion model and related fields
- Signature system (Phase 13) — re-evaluate if needed
- Archive system (Phase 16) — re-evaluate if needed
- WorkflowStage enum (replaced by simpler DocumentStatus)

### 13.4 What's EVALUATED LATER
- OCR / text extraction (when Arabic tools improve)
- Cloudflare Tunnel for remote admin access
- iPad annotation support
- Electronic signatures
