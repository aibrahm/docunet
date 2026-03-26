# EcsFileNet — System Flow Diagrams

## 1. System Architecture

```mermaid
graph TB

    subgraph Clients
        Desktop["Avalonia Desktop App<br/>(Windows PCs)"]
        Browser["Browser<br/>(iPad / Mac)"]
    end

    subgraph Server["ASP.NET Core Server (Single Windows PC)"]
        API["REST API Controllers<br/>/api/*"]
        Blazor["Blazor Server UI<br/>SignalR"]
        Services["Service Layer<br/>DocumentService, WorkflowService,<br/>SignatureService, ArchiveService, etc."]
        OCR["OCR Background Service<br/>+ Qari Server"]
        DB[(SQLite Database)]
        Files[(File Storage<br/>Local Disk)]
    end

    Desktop -->|"HTTP + JWT Token"| API
    Browser -->|"Cookie Session + SignalR"| Blazor
    API --> Services
    Blazor --> Services
    Services --> DB
    Services --> Files
    Services --> OCR
```

## 2. Authentication Flow (Dual Auth)

```mermaid
flowchart TD
    Request["Incoming Request"] --> Smart{"Policy Scheme<br/>'Smart' Router"}

    Smart -->|"Authorization: Bearer ..."| JWT["JWT Authentication"]
    Smart -->|"No Bearer header"| Cookie["Cookie Authentication<br/>'BlazorAuth'"]

    JWT --> Validate{"Valid Token?"}
    Validate -->|Yes| Authorized["Access Granted"]
    Validate -->|No| Reject401["401 Unauthorized"]

    Cookie --> HasCookie{"Valid Cookie?"}
    HasCookie -->|Yes| Authorized
    HasCookie -->|No| Redirect["/login"]

    subgraph Desktop Login
        DL1["POST /api/auth/login<br/>{username, password}"] --> DL2{"Windows?"}
        DL2 -->|Yes| DL3["Active Directory<br/>Validation"]
        DL2 -->|No + DevAuth| DL4["Accept Any<br/>(Dev Mode)"]
        DL3 --> DL5["Return JWT Token"]
        DL4 --> DL5
    end

    subgraph Blazor Login
        BL1["GET /login<br/>Static SSR Form"] --> BL2["POST Form<br/>{username, password}"]
        BL2 --> BL3["Validate Credentials"]
        BL3 --> BL4["HttpContext.SignInAsync<br/>Create Cookie"]
        BL4 --> BL5["Redirect to /"]
    end
```

## 3. Document Workflow Stages

```mermaid
stateDiagram-v2
    [*] --> Draft: Document Created

    Draft --> PendingReview: Submit for review

    PendingReview --> UnderReview: Reviewer picks up
    PendingReview --> Rejected: Reviewer rejects

    UnderReview --> PendingApproval: Review complete
    UnderReview --> Rejected: Reviewer rejects
    UnderReview --> PendingReview: Send back

    PendingApproval --> Approved: Approver approves
    PendingApproval --> Rejected: Approver rejects
    PendingApproval --> UnderReview: Send back for review

    Approved --> PendingInstructions: Issue instructions

    PendingInstructions --> InExecution: Start execution
    PendingInstructions --> Approved: Send back

    InExecution --> Completed: Work finished
    InExecution --> PendingInstructions: Send back

    Completed --> Archived: Archive document
    Completed --> InExecution: Reopen

    Rejected --> Draft: Restart

    Archived --> [*]
```

## 4. Document Lifecycle (End-to-End)

```mermaid
flowchart TD
    A["Hard copy letter arrives"] --> B["Secretary scans & registers"]

    B --> C{"Enter Metadata"}
    C --> C1["Subject, Sender, Category"]
    C --> C2["Type: Incoming/Outgoing/Internal"]
    C --> C3["Urgency: Normal/Urgent/Immediate"]
    C --> C4["Confidentiality: Public to TopSecret"]

    C1 & C2 & C3 & C4 --> D["System Auto-generates"]
    D --> D1["Reference: 15/ص or 15/و"]
    D --> D2["Barcode: ECS-2026-000015"]

    D1 & D2 --> E["Print Barcode Label<br/>Stick on hard copy"]

    E --> F["Upload Scanned PDF<br/>(Version 1)"]
    F --> G["OCR Queue<br/>(Background Processing)"]

    F --> H["Route to Admin<br/>(PendingReview)"]

    H --> I["Admin Reviews<br/>(digital + hard copy)"]
    I --> J["Admin writes directions<br/>on hard copy page 1"]

    J --> K["Secretary re-scans page 1<br/>(Version 2: page replaced)"]
    K --> G

    I --> L["Admin approves/signs digitally<br/>(PendingApproval → Approved)"]

    L --> M["Route to Sections<br/>(PendingInstructions → InExecution)"]

    M --> N["Sections work on document"]
    N --> N1["Add comments"]
    N --> N2["Link related documents"]
    N --> N3["Upload attachments"]
    N --> N4["Add signatures"]

    N1 & N2 & N3 & N4 --> O["Mark Completed"]

    O --> P["Archive"]
    P --> P1["Set retention period<br/>(default 60 months)"]
    P --> P2["Searchable by barcode,<br/>full text, metadata"]
```

## 5. Signature Flow

```mermaid
stateDiagram-v2
    [*] --> RequirementCreated: Create Signature Requirement

    state RequirementCreated {
        [*] --> Pending
        note right of Pending
            Role: Officer / DepartmentHead /
            DirectorGeneral / Minister
            Assigned to specific user
            Optional: page/position coordinates
        end note
    }

    Pending --> Signed: Capture Signature
    Pending --> Rejected: Reject with Reason
    Pending --> Pending: Reassign to Another User
    Pending --> Deleted: Delete Requirement

    state Signed {
        [*] --> SignedState
        note right of SignedState
            Captures: signature image (PNG),
            signer name, email, phone, notes
            Timestamp recorded
            Cannot be deleted
        end note
    }

    state Rejected {
        [*] --> RejectedState
        note right of RejectedState
            Requires rejection reason
            Timestamp recorded
        end note
    }

    Signed --> [*]
    Rejected --> [*]
```

## 6. Signature Capture Detail

```mermaid
sequenceDiagram
    actor User
    participant UI as Blazor UI / Desktop
    participant Svc as SignatureService
    participant DB as Database

    User->>UI: Click "Add Signature"
    UI->>Svc: CreateSignatureRequirementAsync()
    Svc->>DB: Insert DocumentSignature (Pending)
    Svc-->>UI: SignatureDto

    User->>UI: Click "Sign" on pending signature
    UI->>UI: Open signature pad canvas
    User->>UI: Draw signature + enter name/email
    UI->>Svc: CaptureSignatureAsync(image, name, email)
    Svc->>DB: Update status=Signed, store image
    Svc-->>UI: Updated SignatureDto

    Note over User,DB: OR

    User->>UI: Click "Reject"
    UI->>UI: Enter rejection reason
    UI->>Svc: RejectSignatureAsync(reason)
    Svc->>DB: Update status=Rejected, store reason
    Svc-->>UI: Updated SignatureDto
```

## 7. File Version Management

```mermaid
flowchart LR
    subgraph Version1["Version 1 (Original Scan)"]
        V1["Full document PDF<br/>Clean copy"]
    end

    subgraph Version2["Version 2 (After Admin Review)"]
        V2["Page 1 replaced with<br/>admin-annotated scan<br/>Pages 2..N unchanged"]
    end

    subgraph Storage["File Storage"]
        S1["documents/{docId}/v1/file.pdf"]
        S2["documents/{docId}/v2/file.pdf"]
        SA["attachments/{docId}/{attId}/file.ext"]
    end

    V1 -->|"Stored as"| S1
    V2 -->|"Stored as"| S2

    S1 -->|"OCR"| OCR1["Text Extraction<br/>+ Keywords"]
    S2 -->|"OCR"| OCR2["Re-extract text<br/>from new version"]
```

## 8. Audit Trail

```mermaid
flowchart LR
    subgraph Actions["Tracked Actions"]
        Doc["Document<br/>Viewed/Created/<br/>Updated/Deleted"]
        WF["Workflow<br/>Transitioned/<br/>Assigned/Commented"]
        Sig["Signature<br/>Requested/<br/>Signed/Rejected"]
        Arch["Archive<br/>Archived/<br/>Unarchived"]
        File["Attachment<br/>Viewed/Uploaded/<br/>Deleted"]
        Auth["Auth<br/>LoggedIn/<br/>LoggedOut"]
        Ann["Annotation<br/>Created/Updated/<br/>Deleted"]
        Link["Link<br/>Created/Deleted"]
    end

    Doc & WF & Sig & Arch & File & Auth & Ann & Link --> AuditSvc["AuditService.LogAsync()"]

    AuditSvc --> Record["Audit Record"]

    subgraph Record
        R1["Action + Entity + EntityId"]
        R2["Username + DisplayName"]
        R3["IP Address + User Agent"]
        R4["Timestamp + Details JSON"]
    end
```
