# ORBIT INSTA WEBSITE — Consumer Integration

Status: **legacy integration remains live; Orbit Trust adapter not implemented yet.**

Consumer repository: `E:\ORBIT_INSTA_WEBSITE`

Existing privacy UI, Astro endpoints, Cloudflare Worker and D1 persistence remain in the website. See `../../docs/EXISTING_IMPLEMENTATION_MAP.md` for the verified file map and safe extraction sequence.

Target integration pattern:

1. Website browser submits forms only to the website backend.
2. Website backend authenticates to Orbit Trust using a server-side credential.
3. Orbit Trust returns a scoped response; the website does not expose service secrets to the browser.
4. Product-specific consent and privacy-request actions are completed through a versioned adapter contract.
5. Webhook deliveries are authenticated, idempotent and auditable.

No API URL, key, token, webhook secret or production endpoint is configured in this scaffold.