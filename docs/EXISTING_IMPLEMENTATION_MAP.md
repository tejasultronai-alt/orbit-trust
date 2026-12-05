# Existing ORBIT INSTA Privacy Implementation — Migration Map

## Current source of truth

The working DPDP/privacy implementation remains part of the Astro/Cloudflare project at `E:\ORBIT_INSTA_WEBSITE`. These are verified existing source paths:

- `src/pages/privacy.astro` — public privacy centre page
- `src/pages/api/privacy-request.ts` — privacy-request intake endpoint
- `src/scripts/privacy-forms.ts` — privacy request form client behaviour
- `src/scripts/contact-form.ts` — contact form client behaviour
- `src/data/privacy.ts` — notice version and privacy request types/labels
- `migrations/0003_dpdp_privacy.sql` — D1 schema migration
- `scripts/privacy-requests.ps1` — guarded operator workflow
- `docs/DPDP_IMPLEMENTATION_RUNBOOK.md` — operational runbook

## Why these files were not moved

The website currently imports and serves these paths as part of its production build and Worker routes. A filesystem move without replacing the imports, D1 bindings, routes and deployment configuration would break the live site. The files are not a standalone Orbit Trust service; they are the existing ORBIT INSTA consumer implementation.

## Extraction plan

1. Model Orbit Trust domain entities, API contracts and application/tenant authorisation.
2. Implement the independent service and its own database migrations.
3. Build an ORBIT INSTA adapter that calls Orbit Trust from trusted server-side Worker code.
4. Migrate notice metadata, consent receipts and privacy request records with a reviewed, repeatable migration; preserve audit evidence and references.
5. Verify API security, tenant isolation, duplicate/retry behaviour, rights-request lifecycle and rollback in a non-production environment.
6. Switch the website backend to the service only after all tests pass; keep public privacy page content product-owned and locally renderable.
7. Remove legacy endpoints or tables only after a verified production cutover and backup/restore check.

## Do not do

- Do not delete the existing D1 tables or migration.
- Do not move Astro pages into the service backend.
- Do not copy production secrets or personal data into this workspace.
- Do not claim the service is live or that products are integrated until end-to-end tests confirm it.