# Cirreum Storage for Browsers

[![NuGet Version](https://img.shields.io/nuget/v/Cirreum.Storage.Browser.svg?style=flat-square)](https://www.nuget.org/packages/Cirreum.Storage.Browser/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Cirreum.Storage.Browser.svg?style=flat-square)](https://www.nuget.org/packages/Cirreum.Storage.Browser/)
[![GitHub Release](https://img.shields.io/github/v/release/cirreum/Cirreum.Storage.Browser?style=flat-square)](https://github.com/cirreum/Cirreum.Storage.Browser/releases)
[![.NET](https://img.shields.io/badge/.NET-11.0-003D8F?style=flat-square)](https://dotnet.microsoft.com/)

The contract for the local and session storage of the browser, for Blazor WebAssembly applications.

## Overview

This package has no implementation and no dependencies. A Cirreum WebAssembly application already has the services
registered and ready when its first page loads, so there is nothing to set up. Reference this package from a library that
works with storage.

| Service | Shared by | Kept until |
|---|---|---|
| `ILocalStorageService` | Every tab of the site | It is removed |
| `ISessionStorageService` | Nothing: each tab has its own | The tab closes |

## Usage

Inject the one you need. Both have the same methods, from `IAsyncStorageService`:

```csharp
public sealed class DraftStore(ILocalStorageService storage) {

	private const string Key = "my-app.draft";

	public Task SaveAsync(Draft draft) => storage.SetItemAsync(Key, draft);

	public Task<Draft?> LoadAsync() => storage.GetItemAsync<Draft>(Key);

	public Task DiscardAsync() => storage.RemoveItemAsync(Key);

}
```

`SetItemAsync` and `GetItemAsync` convert to and from JSON. `SetItemAsStringAsync` and `GetItemAsStringAsync` store a text as
it is. Use the same pair for reading and writing a key.

For an application that is trimmed, pass the source-generated type information:

```csharp
await storage.SetItemAsync("my-app.draft", draft, AppJsonContext.Default.Draft);
```

## Good to know

- **Storage is not safe.** The user and every script on the site can read and change it. Do not keep secrets in it, or base
  a decision about access on it.
- **Storage is shared.** The framework keeps items in it too, so prefix your keys. `ClearAsync` removes everything, not only
  the items of your application.
- **A missing item gives the default of its type.** Use `GetItemAsync<int?>` to tell a missing number from a stored zero.
- **An unreadable item throws a `JsonException`**, for example after the shape of your type changed. Catch it where the value
  is optional, and remove the item.
- **A write can fail**, when storage is full or the browser does not allow it.

## Serialization

Items are serialized with `StorageOptions.JsonSerializerOptions`. The default options are read-only, so assign new ones:

```csharp
builder.Services.Configure<StorageOptions>(options =>
	options.JsonSerializerOptions = new(JsonSerializerDefaults.Web));
```

Items that are already in the browsers of your users are read with the new options too.

For full control, register your own `IStorageSerializer`.

---

**Cirreum Foundation Framework** - Layered simplicity for modern .NET
