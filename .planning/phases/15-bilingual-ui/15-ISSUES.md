# UAT Issues: Phase 15 (Bilingual UI)

**Tested:** 2026-02-04
**Source:** .planning/phases/15-bilingual-ui/*-SUMMARY.md
**Tester:** User via /gsd:verify-work

## Open Issues

### UAT-001: Dashboard title and welcome message not localized

**Discovered:** 2026-02-04
**Phase/Plan:** 15-02
**Severity:** Minor
**Feature:** Dashboard view content
**Description:** The "Dashboard" heading, welcome message, and "Roles:" text in the main content area stay in English when switching to Arabic.
**Expected:** These strings should translate to Arabic
**Actual:** They remain in English ("Dashboard", "Welcome, Dev User (devuser)! All caught up.", "Roles: User, Admin")
**Root cause:** DashboardViewModel.Title, WelcomeMessage, UserRoles are hardcoded or computed in English, not using Resources

### UAT-002: Chart legend labels show enum values in English

**Discovered:** 2026-02-04
**Phase/Plan:** 15-02
**Severity:** Minor
**Feature:** Dashboard charts
**Description:** Pie chart and bar chart legends show workflow stage and document type enum names in English (Draft, PendingReview, Incoming)
**Expected:** Legend labels should be localized
**Actual:** Shows "Draft: 9", "PendingReview", "Incoming" instead of Arabic equivalents
**Root cause:** LiveCharts series labels come from backend enum values, need to be mapped to localized strings in ViewModel

### UAT-003: Arabic font may not render on all systems

**Discovered:** 2026-02-04
**Phase/Plan:** 15-04
**Severity:** Minor
**Feature:** Arabic text rendering
**Description:** Initial testing showed Arabic characters not rendering. Fixed by adding Arabic-compatible font family, but may need testing on Windows.
**Expected:** Arabic text renders correctly on all platforms
**Actual:** Works on macOS after font fix, Windows untested
**Fix applied:** Added DefaultFontFamily in App.axaml with fallback fonts (Segoe UI, SF Arabic, Geeza Pro, Noto Sans Arabic)

## Resolved Issues

[None yet]

---

*Phase: 15-bilingual-ui*
*Tested: 2026-02-04*
