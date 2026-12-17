# S04 — sanitized measured SQL plans

SourceHead: 34099be34cec4d2f7b21d223030539c8f6887c86

Actual cached plan statistics from the owned synthetic benchmark database. Parameter compiled/runtime values are redacted; SHA256 checks cover the sanitized XML. Last-known actual rows/reads describe the last captured execution, not every HTTP sample.

| Query hash / plan | Workload | Kind | Last logical reads | Last returned rows |
|---|---|---|---:|---:|
| [0xCE1099C8AD3FF1C3](0xCE1099C8AD3FF1C3.sqlplan) | ProductAnalytics | LastKnownActual | 89 | 20 |
| [0x0FB172E060563BC8](0x0FB172E060563BC8.sqlplan) | ProductAnalytics | LastKnownActual | 2 | 1 |
| [0xEED7E5715892D849](0xEED7E5715892D849.sqlplan) | ProductAnalytics | LastKnownActual | 17 | 20 |
| [0xBA1796568927B625](0xBA1796568927B625.sqlplan) | MerchantProducts, ProductAnalytics, StoreAnalytics | LastKnownActual | 2 | 1 |
| [0x3F44C0F7F4573774](0x3F44C0F7F4573774.sqlplan) | StoreAnalytics | LastKnownActual | 0 | 1 |
| [0x8F611C180946A74F](0x8F611C180946A74F.sqlplan) | StoreAnalytics | LastKnownActual | 15 | 1 |
| [0x3B1C3BC89F4631FB](0x3B1C3BC89F4631FB.sqlplan) | MerchantProducts | LastKnownActual | 26 | 21 |
| [0x22A465D81B7C41EB](0x22A465D81B7C41EB.sqlplan) | AdminStores | LastKnownActual | 27 | 12 |
| [0x8C42CC2CB0198D3C](0x8C42CC2CB0198D3C.sqlplan) | Search | LastKnownActual | 1704 | 21 |
| [0xC38F058F28B8BE8F](0xC38F058F28B8BE8F.sqlplan) | Search | LastKnownActual | 1972 | 21 |
| [0xB9913EB617D3CA64](0xB9913EB617D3CA64.sqlplan) | Search | LastKnownActual | 2075 | 21 |
| [0x1CC99AC0766324FF](0x1CC99AC0766324FF.sqlplan) | Search | LastKnownActual | 1975 | 21 |
