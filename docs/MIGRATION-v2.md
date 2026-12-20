# Cirreum.Storage.Browser v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11. It also removes the events, which did not work for every change.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 1.x. |
| `IAsyncStorageService.Changing`, `StorageChangingEventArgs` | Decide before calling `SetItemAsync` |
| `IAsyncStorageService.Changed`, `StorageChangedEventArgs` | Raise a notification from the code that writes the item |

## Migration Walkthrough

1. Target `net11.0` and use the .NET 11 SDK.
2. Search for `.Changing +=` and `.Changed +=` on a storage service. Give the items that others follow a class of their own,
   and let it notify them after it wrote the item.
3. An implementation of `IAsyncStorageService` removes the two events. It no longer has to read the old value before a write.

## What Didn't Change

- Every method of `IAsyncStorageService`, `ILocalStorageService`, `ISessionStorageService` and `IStorageSerializer`.
- The stored format. Items that are already in the browser stay readable.

## Downstream Package Impact

Every package and application that references `Cirreum.Storage.Browser` moves to `net11.0` with its own major.
