# 🎨 Plannify Design System — "The Architectural Ledger"

**Version**: 1.0  
**Last Updated**: March 31, 2026  
**Status**: Active

---

## 1. Overview & Creative North Star: "The Architectural Ledger"

This design system moves away from the "generic SaaS" aesthetic toward a high-end, editorial experience. We call our North Star **The Architectural Ledger**. The goal is to present complex academic and scheduling data with the precision of a blueprint and the elegance of a luxury publication.

We achieve this through:

*   **Intentional Asymmetry:** Utilizing the 220px fixed sidebar as a heavy anchor against a fluid, airy main canvas.
*   **Tonal Depth:** Replacing harsh lines with sophisticated background shifts.
*   **Typographic Authority:** Using "DM Sans" for structured navigation and "Inter" for high-legibility data density.

### Philosophy

Plannify is not just a scheduling tool—it's a **system of record** for academic institutions. Every color choice, every whitespace decision, every typographic hierarchy reflects that mission. We treat the interface as a **stacked ledger of information**, where each layer builds upon the previous with intentional restraint and precision.

---

## 2. Colors & Surface Philosophy

### Color Palette

| Role | Color | Hex | Use Case |
|------|-------|-----|----------|
| Primary Action | Sky Blue | `#4f7ef8` | Buttons, Links, Active States |
| Primary Action Deep | Deep Blue | `#2d5cd4` | Hover state, Emphasized CTAs |
| Sidebar Background | Dark Charcoal | `#1e2433` | Fixed 220px sidebar |
| Main Canvas | Light Lavender | `#f4f6fb` | Primary content area background |
| Card Surface | Pure White | `#ffffff` | Floating cards, modals, popovers |
| Primary Text | Charcoal Ink | `#1a2035` | All body text, high contrast |
| Secondary Text | Muted Slate | `#8b95b0` | Metadata, sidebar secondary labels |
| Semantic Success | Vibrant Green | `#22c55e` | Confirmations, active states |
| Semantic Warning | Amber | `#f59e0b` | Cautionary messages, pending states |
| Semantic Danger | Red | `#ef4444` | Errors, destructive actions |
| Ghost Border | Soft Lavender | `#e8ecf4` | Input focus, badge outlines (accessibility only) |

### The "No-Line" Rule

**Prohibit the use of 1px solid borders for sectioning the main layout.** Boundaries must be defined by background color shifts. A `surface-container-low` (`#f4f6fb`) section sitting on a `surface` background provides a cleaner, more premium separation than a stroke ever could.

**Exception**: Ghost Borders (`#e8ecf4`) are permitted only for:
- Input field focus states (accessibility)
- Badge/chip outlines (semantic color-matched: green for success, red for danger, etc.)

### Surface Hierarchy & Nesting

Treat the UI as a **physical stack of materials**:

1.  **Base Layer**
    - Sidebar: `#1e2433` (Dark anchor, fixed 220px)
    - Main Canvas: `#f4f6fb` (Fluid, airy backdrop)

2.  **Intermediate Layer**
    - Top Bar/Header: Sticky White (`#ffffff`) with Glassmorphism backdrop-blur (10px)
    - Status Bar: Light Grey (`#f4f6fb`)

3.  **Action Layer**
    - White Cards: `#ffffff` with `0.06` opacity ambient shadow
    - Floating Modals: `#ffffff` with elevated shadow
    - Badges/Chips: Color-matched fills with Ghost Border accents

### Signature Textures

For primary CTAs and active states, use a **subtle linear gradient** transitioning from `#4f7ef8` to `#2d5cd4` at a 135-degree angle:

```css
background: linear-gradient(135deg, #4f7ef8 0%, #2d5cd4 100%);
```

This adds "soul" and depth to buttons that flat hex codes lack. The gradient suggests movement and progression—appropriate for an academic scheduling system in constant flow.

---

## 3. Typography

Our typography scale leverages **DM Sans** for structural headers and **Inter** for the working "body" of the application, creating a distinct editorial contrast.

*   **DM Sans (Display/Headers):** Modern, geometric, authoritative. Used for navigation and headlines to establish hierarchy.
*   **Inter (Body/Labels):** Exceptional x-height for dense data grids. All operational text uses Inter's clarity.
*   **JetBrains Mono (Data/Timestamps):** Technical precision for IDs, durations, and synchronization markers.

### Typography Scale

| Level | Font | Size | Weight | Line Height | Use Case |
|-------|------|------|--------|-------------|----------|
| Headline-LG | DM Sans | 2.0rem (32px) | 700 | 1.2 | Primary page titles, Dashboard header |
| Headline-MD | DM Sans | 1.5rem (24px) | 700 | 1.2 | Section headers, Modal titles |
| Title-MD | Inter | 1.125rem (18px) | 500 | 1.4 | Card headers, Sidebar active item |
| Title-SM | Inter | 1rem (16px) | 500 | 1.4 | Subsection titles, Form labels |
| Body-MD | Inter | 0.875rem (14px) | 400 | 1.6 | General content, Table cells, descriptions |
| Body-SM | Inter | 0.8125rem (13px) | 400 | 1.6 | Secondary content, Help text |
| Label-MD | Inter | 0.75rem (12px) | 500 | 1.4 | Badges, button labels, metadata |
| Label-SM | Inter | 0.6875rem (11px) | 500 | 1.4 | Tiny metadata, timestamps, status indicators |
| Code-MD | JetBrains Mono | 0.875rem (14px) | 400 | 1.5 | Duration slots (e.g., "09:00–10:30"), IDs |

### Typography Hierarchy Rules

- **Headlines (DM Sans)** command attention. They set the context for sections.
- **Body (Inter)** carries dense information. Its tall x-height ensures legibility in compressed academic schedules.
- **Code (JetBrains Mono)** signals precision. Always use for times and slot durations to allow readers to scan quickly.

#### Example Usage in Timetable Slots:

```html
<!-- Slot Header: Title-MD -->
<div class="slot-header" style="font-family: Inter; font-size: 1.125rem; font-weight: 500;">
    CS301 Theory
</div>

<!-- Teacher Name: Body-MD -->
<div class="slot-teacher" style="font-family: Inter; font-size: 0.875rem; font-weight: 400;">
    Dr. John Doe
</div>

<!-- Duration: Code-MD (JetBrains Mono) -->
<div class="slot-time" style="font-family: JetBrains Mono; font-size: 0.875rem;">
    09:00–10:30
</div>
```

---

## 4. Elevation & Depth

### The Layering Principle

Depth is achieved by **stacking** surface tiers. Place a White Card (`#ffffff`) on the Main Background (`#f4f6fb`) to create a soft, natural lift without artificial borders.

### Ambient Shadows

For floating elements (Modals, Popovers, Dropdowns), use **Atmospheric Shadows**:

```css
shadow: 0 2px 8px rgba(26, 32, 53, 0.06);
```

The shadow is a tinted version of our Primary Text color (`#1a2035`), making it feel like **natural ambient light** rather than a harsh drop-shadow. This reinforces the "ledger" aesthetic—as if light is naturally cascading across physical pages.

### Layering in Practice

```
Layer 1 (Base):       Main Canvas #f4f6fb
Layer 2 (Intermediate): Dark Sidebar #1e2433 + White Top Bar #ffffff
Layer 3 (Action):     White Cards #ffffff + Ambient Shadow (0.06 opacity)
Layer 4 (Modal):      White Modal #ffffff + Enhanced Shadow (0.12 opacity)
```

### The "Ghost Border" Fallback

If a border is **required for accessibility** in input fields or badges, use a **Ghost Border**:

```css
border: 1px solid #e8ecf4;
```

**Critical Rule**: *Never* use high-contrast borders for layout containers. They fragment the "ledger." Ghost borders exist only for form interaction states and semantic chips.

---

## 5. Components

### 5.1 Buttons

#### Primary Button

```css
.btn-primary {
    border-radius: 8px;
    background: linear-gradient(135deg, #4f7ef8 0%, #2d5cd4 100%);
    color: #ffffff;
    padding: 10px 16px;
    font-family: Inter;
    font-size: 0.875rem;
    font-weight: 500;
    border: none;
    cursor: pointer;
    transition: all 200ms ease-in-out;
}

.btn-primary:hover {
    background: #2d5cd4;
    box-shadow: 0 4px 12px rgba(79, 126, 248, 0.2);
    transform: translateY(-1px);
}

.btn-primary:active {
    transform: translateY(0);
    box-shadow: 0 2px 4px rgba(79, 126, 248, 0.1);
}
```

#### Outlined Button

```css
.btn-outlined {
    border-radius: 8px;
    background: transparent;
    border: 1.5px solid #4f7ef8;
    color: #4f7ef8;
    padding: 9px 15px;
    font-family: Inter;
    font-size: 0.875rem;
    font-weight: 500;
    cursor: pointer;
    transition: all 200ms ease-in-out;
}

.btn-outlined:hover {
    background: rgba(79, 126, 248, 0.04);
    color: #2d5cd4;
    border-color: #2d5cd4;
}
```

#### Secondary/Danger Button

```css
.btn-danger {
    border-radius: 8px;
    background: transparent;
    border: 1.5px solid #ef4444;
    color: #ef4444;
    padding: 9px 15px;
    font-family: Inter;
    font-size: 0.875rem;
    font-weight: 500;
    cursor: pointer;
    transition: all 200ms ease-in-out;
}

.btn-danger:hover {
    background: rgba(239, 68, 68, 0.08);
    border-color: #dc2626;
    color: #dc2626;
}
```

---

### 5.2 The Sidebar (The Anchor)

The sidebar is the **heavy anchor** of the interface. It remains dark and stable while content flows within the main canvas.

```css
.sidebar {
    width: 220px;
    position: fixed;
    left: 0;
    top: 0;
    height: 100vh;
    background-color: #1e2433;
    padding: 24px 0;
    overflow-y: auto;
    z-index: 900;
}

.sidebar-item {
    padding: 12px 16px;
    color: #8b95b0;
    font-family: DM Sans;
    font-size: 0.875rem;
    font-weight: 600;
    cursor: pointer;
    transition: all 200ms ease-in-out;
    position: relative;
}

.sidebar-item:hover {
    color: #ffffff;
    background-color: rgba(79, 126, 248, 0.1);
}

.sidebar-item.active {
    background-color: #262d42;
    color: #ffffff;
    border-left: 3px solid #4f7ef8;
    padding-left: 13px;
}
```

**Key Principles**:
- Secondary text is `#8b95b0` (muted, not aggressive)
- Active item gets a 3px left border accent (never a full-width highlight)
- No borders separating items—breathing room via padding
- Hover state is subtle: slight background tint + text brightening

---

### 5.3 Specialized Academic Slots (Badges)

These use a **soft-fill approach** with a color-matched "Ghost Border":

#### Theory Slot

```css
.slot-theory {
    background-color: #dcfce7;
    border: 1px solid #22c55e;
    border-radius: 99px;
    padding: 6px 12px;
    font-family: Inter;
    font-size: 0.75rem;
    font-weight: 500;
    color: #166534;
}
```

#### Lab Slot

```css
.slot-lab {
    background-color: #dbeafe;
    border: 1px solid #3b82f6;
    border-radius: 99px;
    padding: 6px 12px;
    font-family: Inter;
    font-size: 0.75rem;
    font-weight: 500;
    color: #1e40af;
}
```

#### Break/Gap Slot

```css
.slot-gap {
    background-color: #f1f5f9;
    border: 1px solid #94a3b8;
    border-radius: 99px;
    padding: 6px 12px;
    font-family: Inter;
    font-size: 0.75rem;
    font-weight: 500;
    color: #475569;
}
```

#### Practical Slot

```css
.slot-practical {
    background-color: #fef3c7;
    border: 1px solid #f59e0b;
    border-radius: 99px;
    padding: 6px 12px;
    font-family: Inter;
    font-size: 0.75rem;
    font-weight: 500;
    color: #92400e;
}
```

**Principle**: Pill shape (`border-radius: 99px`) provides high visual distinction against rectangular cards. The "Ghost Border" matches the semantic color for accessibility context-cluing.

---

### 5.4 Cards & Lists

#### Card Container

```css
.card {
    background-color: #ffffff;
    border-radius: 12px;
    padding: 20px;
    box-shadow: 0 2px 8px rgba(26, 32, 53, 0.06);
    transition: box-shadow 200ms ease-in-out;
}

.card:hover {
    box-shadow: 0 4px 16px rgba(26, 32, 53, 0.12);
}
```

**Critical Rule**: Forbid the use of divider lines. Instead:

```css
.card-section {
    padding: 0;
    margin-bottom: 20px;
}

.card-section:last-child {
    margin-bottom: 0;
}

.card-section:not(:last-child) {
    border-bottom: none; /* NO DIVIDER LINES */
    padding-bottom: 20px;
}
```

Use vertical whitespace (Spacing Scale `20px` or `1.25rem`) to separate logical sections within a card.

#### List Items

```css
.list-item {
    padding: 12px 16px;
    border-radius: 6px;
    display: flex;
    align-items: center;
    justify-content: space-between;
    transition: background-color 200ms ease-in-out;
}

.list-item:hover {
    background-color: #f4f6fb;
}

.list-item + .list-item {
    margin-top: 8px; /* No divider—spacing only */
}
```

---

### 5.5 Inputs & Form Fields

```css
.form-control {
    border: none;
    border-bottom: 2px solid transparent;
    background-color: #f4f6fb;
    padding: 10px 12px;
    border-radius: 6px;
    font-family: Inter;
    font-size: 0.875rem;
    color: #1a2035;
    transition: all 200ms ease-in-out;
}

.form-control:focus {
    outline: none;
    background-color: #ffffff;
    border-bottom-color: #4f7ef8;
    box-shadow: 0 0 0 3px rgba(79, 126, 248, 0.1);
}

.form-control::placeholder {
    color: #8b95b0;
}

.form-control:disabled {
    background-color: #f4f6fb;
    color: #8b95b0;
    cursor: not-allowed;
}
```

**Pattern**: No border by default, but a **focus bottom-border** adds a precise accent line—elegant, not overwhelming.

---

## 6. Spacing & Layout Grid

### Spacing Scale

| Unit | Value | Use Case |
|------|-------|----------|
| XS | 4px | Micro-spacing between inline elements |
| SM | 8px | Compressed components, tight lists |
| MD | 12px | Standard padding within cards |
| LG | 16px | Comfortable padding for sections |
| XL | 24px | Major section separation, card gutter |
| 2XL | 32px | Page-level spacing, top/bottom margins |

### Main Layout Grid

```
┌─────────────────────────────────────────┐
│         Header (Sticky, Z=1000)         │
├──────────────┬──────────────────────────┤
│              │                          │
│  Sidebar     │   Main Content Area      │
│  (220px)     │   (Fluid, Max 1400px)   │
│  (Fixed)     │   Padding: 24px          │
│              │                          │
└──────────────┴──────────────────────────┘
```

**Rules**:
- Sidebar: **220px fixed**, always visible (desktop), collapsible on tablet
- Main Content: Fluid width, max `1400px` for readability
- Gutters: `24px` padding inside content area
- Card Grid: 3-column on desktop, 2-column on tablet, 1-column on mobile

---

## 7. Responsive Design

### Breakpoints

| Device | Width | Sidebar | Layout |
|--------|-------|---------|--------|
| Mobile | < 768px | Collapsible (hamburger) | Single column, full width |
| Tablet | 768px–1024px | Collapsible | 2-column grid for cards |
| Desktop | > 1024px | Fixed 220px | 3-column grid, fixed sidebar |

### Mobile Sidebar Pattern

```css
@media (max-width: 768px) {
    .sidebar {
        position: fixed;
        left: -220px;
        transition: left 200ms ease-in-out;
        z-index: 1000;
    }

    .sidebar.open {
        left: 0;
        box-shadow: 2px 0 16px rgba(26, 32, 53, 0.2);
    }

    .content {
        margin-left: 0;
    }
}
```

---

## 8. Do's and Don'ts

### ✅ Do

*   **Do** use `JetBrains Mono` for all time-based data to ensure tabular alignment.
*   **Do** allow the sidebar to remain dark (`#1e2433`) even if the main theme is light; it provides the necessary "Architectural" weight.
*   **Do** use Glassmorphism (Backdrop-blur 10px) on the Top Bar to allow the content to scroll elegantly beneath it:
    ```css
    .header {
        backdrop-filter: blur(10px);
        background-color: rgba(255, 255, 255, 0.95);
    }
    ```
*   **Do** embrace vertical whitespace. Breathe room between sections signals editorial elegance.
*   **Do** maintain 12px border-radius for cards and modals—sharp corners feel industrial; 12px feels curated.
*   **Do** use the gradient on all primary CTAs. It's a signature of the system.
*   **Do** test with real data. Academic timetables are dense; ensure your layouts don't collapse under weight.

### ❌ Don't

*   **Don't** use 100% black for any text. Use Primary Text `#1a2035` instead. Black feels harsh; dark charcoal feels intentional.
*   **Don't** use standard "system" shadows. Only use the `0 2px 8px rgba(26, 32, 53, 0.06)` ambient shadow. System shadows look cheap.
*   **Don't** use borders to separate the Top Bar from the Main Content if a subtle background color shift can achieve the same result.
*   **Don't** create divider lines within cards or lists. Use whitespace instead. Lines fragment the ledger.
*   **Don't** use more than 3 font sizes on a single page. Typography hierarchy should feel inevitable, not arbitrary.
*   **Don't** add decorative animations. Every transition should have purpose (feedback, state change, navigation). Plannify is serious software.
*   **Don't** use the secondary text color (`#8b95b0`) for critical information. Reserve it for metadata and hints.
*   **Don't** ignore accessibility. Ghost borders, sufficient contrast, and keyboard navigation are non-negotiable.

---

## 9. Implementation Checklist

### Before launching any feature, verify:

- [ ] All text is either `#1a2035` (primary) or `#8b95b0` (secondary). No other grays.
- [ ] Buttons use the gradient: `linear-gradient(135deg, #4f7ef8 0%, #2d5cd4 100%)`
- [ ] Cards have 12px radius and `0 2px 8px rgba(26, 32, 53, 0.06)` shadow
- [ ] Header uses Glassmorphism with `backdrop-filter: blur(10px)`
- [ ] Sidebar is fixed 220px with `#1e2433` background
- [ ] No 1px solid borders in layout; use Ghost Border (`#e8ecf4`) only for inputs/badges
- [ ] All time data in slots uses JetBrains Mono
- [ ] Spacing follows scale (8px, 12px, 16px, 24px, 32px)
- [ ] All modals are white with elevated shadow
- [ ] Semantic slots (Theory/Lab/Gap) match color palette exactly
- [ ] Active sidebar item has 3px left border, not full highlight
- [ ] Forms: focus state adds blue bottom-border and light glow

---

## 10. Component Library Quick Reference

### Color Quick Copy

```css
/* Primary Actions */
--primary: #4f7ef8;
--primary-deep: #2d5cd4;

/* Surfaces */
--sidebar-bg: #1e2433;
--canvas-bg: #f4f6fb;
--card-bg: #ffffff;
--ghost-border: #e8ecf4;

/* Text */
--text-primary: #1a2035;
--text-secondary: #8b95b0;

/* Semantic */
--success: #22c55e;
--warning: #f59e0b;
--danger: #ef4444;
```

### Shadow Quick Copy

```css
/* Ambient Shadow (Default) */
--shadow-sm: 0 2px 8px rgba(26, 32, 53, 0.06);

/* Elevated Shadow (Hover) */
--shadow-md: 0 4px 16px rgba(26, 32, 53, 0.12);

/* High Elevation (Modal/Popup) */
--shadow-lg: 0 8px 24px rgba(26, 32, 53, 0.15);
```

### Radius Quick Copy

```css
--radius-sm: 6px;
--radius-md: 8px;
--radius-lg: 12px;
--radius-pill: 99px;
```

---

## 11. Design Tokens Summary

| Category | Token | Value |
|----------|-------|-------|
| **Color** | Primary | #4f7ef8 |
| **Color** | Primary Deep | #2d5cd4 |
| **Color** | Sidebar | #1e2433 |
| **Color** | Canvas | #f4f6fb |
| **Color** | Card | #ffffff |
| **Color** | Text Primary | #1a2035 |
| **Color** | Text Secondary | #8b95b0 |
| **Color** | Success | #22c55e |
| **Color** | Warning | #f59e0b |
| **Color** | Danger | #ef4444 |
| **Color** | Ghost Border | #e8ecf4 |
| **Typography** | Display Font | DM Sans |
| **Typography** | Body Font | Inter |
| **Typography** | Code Font | JetBrains Mono |
| **Spacing** | Baseline Grid | 4px |
| **Spacing** | Sidebar Width | 220px |
| **Shadow** | Ambient | `0 2px 8px rgba(26, 32, 53, 0.06)` |
| **Radius** | Standard | 8px |
| **Radius** | Card | 12px |
| **Radius** | Pill | 99px |

---

## 12. Evolution & Future Enhancements

### Dark Mode (Planned v1.1)

*   Invert the palette: Keep the sidebar dark, switch main canvas to `#1a1f2e`.
*   Primary action color becomes slightly brighter for contrast: `#5a8dff`.
*   Text colors invert: Primary text → `#f4f6fb`, secondary → `#a8b2c4`.

### Internationalization (i18n) Considerations

*   DM Sans and Inter support Latin, Cyrillic, Greek, and extended character sets.
*   JetBrains Mono supports monospace rendering across all scripts.
*   Ensure padding accommodates RTL languages if expanding globally.

### Animation & Microinteractions (Future)

*   Status transitions (pending → confirmed) use a 300ms ease-in-out cubic bezier.
*   Loading states: Skeleton screens mimic card layout; no spinners (they're distracting).
*   Conflict alerts: Slide in from top with a subtle bounce; auto-dismiss after 5 seconds.

---

## Appendix: Historical Context

**The Architectural Ledger** was born from observing luxury organizations (law firms, architecture studios, high-end publishing houses). They don't use bright colors, rounded corners, and heavy shadows. They use **intentional hierarchy**, **breathing room**, and **precision typography**. Plannify adopted this language to signal professionalism and authority in academic scheduling—because institutions trust systems that feel serious, not frivolous.

---

**Design System Maintained By**: Design & UX Team  
**For Questions**: See the UI_COMPONENTS.md and ARCHITECTURE.md for implementation examples.
