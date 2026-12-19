# Category country filters

Country links use `?country=it` (two-letter codes) and the category's normal server-side product query. Price, sorting, page size and view mode keep the country selection. Selecting another country resets pagination; Show all removes only the country and page parameters.

Assign an authoritative country using the existing product tags editor: `country:it`, `country:gb`, `country:de`, `country:jp`, `country:kr`, `country:th`, `country:us`, `country:mx`, `country:ca`, `country:jo`, `country:sa`, or `country:tr`. These tags take precedence over description matching. Products with another explicit country tag cannot leak into a different country's results.

For the existing catalog without country metadata, the filter matches explicit country names or nationality words in the original English product name and short description. It does not guess from region, packaging, flavour, or brand. Generic products remain accessible with Show all. Descriptive references are not proof of manufacturing origin; add country tags after reviewing the actual product information when exact origin is required.

Featured products join the normal paged list while a country is selected. Filtering happens before totals and pagination and preserves the existing publication, store, availability and ACL checks. Unknown country codes return no products.

Backend changes require rebuilding and restarting the web application. No schema migration is required.
