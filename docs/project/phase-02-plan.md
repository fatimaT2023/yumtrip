# Phase 02 — Homepage implementation

Goal: finish the bilingual Yumtrip homepage using genuine stock photographs and official product packshots, with working navigation and responsive layouts.

Design: preserve forest green #10372C, pink #FF4D7E, mint #EDF6EE, paper #FFFAF2 and yellow #FFD54A. Use Bricolage Grotesque for Latin display, Plus Jakarta Sans for body and IBM Plex Sans Arabic for RTL. Keep the hero as the main visual moment; use a composition of genuine branded packs, destination photography, a four-product selection, an editorial occasion section, a useful taste guide, order steps, native FAQ and branded footer.

Implementation:
- [ ] Download and record genuine photo sources; retain local optimized WebP files.
- [ ] Replace generated hero/region assets and missing promo image.
- [ ] Render four existing homepage products with matching real packshots, server prices and native cart/wishlist behavior; leave the full catalog for phase 03.
- [ ] Remove promises of free shipping, ready gift packaging and an available AI assistant until configured. Replace the dead AI action with real taste-search links.
- [ ] Replace default external social links and generic footer with bilingual store navigation. Preserve nopCommerce attribution and native widget zones.
- [ ] Check the actual page for one H1, complete images, working category/product/search/cart links, FAQ keyboard use and responsive widths 320/375/768/1440.
- [ ] Build, run relevant existing tests, record browser evidence and remaining catalog scope.

Baseline failures observed before editing: generated hero, four generated region images, eight default product images, nonexistent promo-box.jpg and unconnected Snack Buddy button. These must be absent from the final homepage.

No framework upgrades, new runtime dependencies, database schema changes, commits or pushes are planned. A theme snapshot was saved to .local-backups/phase-02-before/Yumtrip-theme.zip.
