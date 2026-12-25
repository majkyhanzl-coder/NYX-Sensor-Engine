# Local interface v1

Example only (synthetic)
```json
{"schema":1,"timestamp":"2026-01-01T00:00:00.000Z","rows":[{"group":"CPU","device":"d1","model":"Example","ordinal":0,"name":"CPU Package","type":"Temperature","value":42}]}
```
At most 512 rows, 524288 UTF-8 bytes. Device IDs and ordinals are local to
one enumeration. Do not persist them as hardware identities. Values use
the library units (°C, MHz, W, V, RPM, %). A missing value is null.

Optional legacy mode takes a random 32-character lowercase hexadecimal token.
A same-user client creates Local\NYX03_<token> (524304 bytes), zeroes it and
changes the 32-bit heartbeat at offset 4 at least once per five seconds.
Set offset 0 to 1 to request stop. All integer fields are little-endian 32-bit.
Read offset 8 (sequence), then 12 (payload length), then payload from 16.
Reject invalid lengths, zero or odd sequences and changed sequences after copying.
A failure can produce an error object with the exception type.
The engine checks for 15 seconds of unchanged heartbeat between hardware calls.
This is not a hard timeout. A token does not authenticate a peer.
