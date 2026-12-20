# Cirreum.Storage.Browser 2.0.0-preview.1 — the move to .NET 11

The first preview of Cirreum.Storage.Browser 2.0.0.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 1.x, which continues to be serviced.

**No more events.** `Changing` and `Changed` were not raised when items were removed, and a cancelled write looked like a
successful one. Without them, an implementation no longer has to read the old value before every write.

**The rest of the API is the same.** Code that reads and writes items works without changes, and items that are already in the
browser stay readable.

**Better documentation.** The README no longer describes registration methods that do not exist, and the comments say what
happens with missing and unreadable items.

## Compatibility

Breaking in the target framework and for code that uses the events: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a
prerelease; the 2.0.0 surface may still change before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
