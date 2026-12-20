# Cirreum.Storage.Browser Changelog

All notable changes to **Cirreum.Storage.Browser** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

For detailed migration steps on major version bumps, see the per-version migration
guides linked at the bottom of each entry.

---

## [Unreleased]

### Changed

- Targets `net11.0`.

### Removed

- The `Changing` and `Changed` events of `IAsyncStorageService`, with `StorageChangingEventArgs` and
  `StorageChangedEventArgs`. They were not raised when items were removed, and a cancelled write looked like a successful one.

### Fixed

- The README described registration methods that do not exist. A Cirreum WebAssembly application has the services registered.
- The documentation says what happens with missing and unreadable items, what `ClearAsync` removes, and that a write can fail.

See [MIGRATION-v2.md](MIGRATION-v2.md).
