namespace Cirreum.Storage;

using System.Collections.Generic;
using System.Text.Json.Serialization.Metadata;

/// <summary>
/// Reads and writes the storage of the browser.
/// </summary>
/// <remarks>
/// <para>
/// Storage belongs to the whole site, and the user can change or clear it at any time. Other code on
/// the site, including the framework, keeps its own items in it.
/// </para>
/// <para>
/// An item needs a key that is not blank.
/// </para>
/// </remarks>
public interface IAsyncStorageService {

	/// <summary>
	/// Prepares the service for use. The application calls this once while it starts.
	/// </summary>
	ValueTask InitializeAsync();

	/// <summary>
	/// Removes every item in storage, including those of the framework and of other code on the site.
	/// </summary>
	/// <remarks>
	/// Use <see cref="RemoveItemsAsync"/> to remove only the items of the application.
	/// </remarks>
	Task ClearAsync();

	/// <summary>
	/// Gets an item, deserialized from JSON.
	/// </summary>
	/// <typeparam name="T">The type of the item.</typeparam>
	/// <param name="key">The key of the item.</param>
	/// <returns>
	/// The item, or the default of <typeparamref name="T"/> when there is none. Use a nullable type,
	/// such as <c>int?</c>, to tell a missing item from a stored zero.
	/// </returns>
	/// <exception cref="System.Text.Json.JsonException">
	/// The stored text is not a <typeparamref name="T"/>. A <see cref="string"/> is returned as it is instead.
	/// </exception>
	Task<T?> GetItemAsync<T>(string key);

	/// <summary>
	/// Gets an item, deserialized from JSON with source-generated type information.
	/// </summary>
	/// <typeparam name="T">The type of the item.</typeparam>
	/// <param name="key">The key of the item.</param>
	/// <param name="typeInfo">The <see cref="JsonTypeInfo"/> for the <typeparamref name="T"/> type.</param>
	/// <returns>
	/// The item, or the default of <typeparamref name="T"/> when there is none. Use a nullable type,
	/// such as <c>int?</c>, to tell a missing item from a stored zero.
	/// </returns>
	/// <exception cref="System.Text.Json.JsonException">
	/// The stored text is not a <typeparamref name="T"/>. A <see cref="string"/> is returned as it is instead.
	/// </exception>
	Task<T?> GetItemAsync<T>(string key, JsonTypeInfo<T> typeInfo);

	/// <summary>
	/// Gets the text of an item, as it is stored.
	/// </summary>
	/// <param name="key">The key of the item.</param>
	/// <returns>The text, or <see langword="null"/> when there is no such item.</returns>
	Task<string?> GetItemAsStringAsync(string key);

	/// <summary>
	/// Gets the key at a position. The browser decides the order, which can
	/// change when items are added or removed.
	/// </summary>
	/// <param name="index">The position, from zero.</param>
	/// <returns>The key, or <see langword="null"/> when there is none at that position.</returns>
	Task<string?> KeyAsync(int index);

	/// <summary>
	/// Determines whether there is an item with a key.
	/// </summary>
	/// <param name="key">The key of the item.</param>
	Task<bool> ContainsKeyAsync(string key);

	/// <summary>
	/// Gets the number of items in storage.
	/// </summary>
	Task<int> LengthAsync();

	/// <summary>
	/// Gets the keys of all items in storage.
	/// </summary>
	Task<IEnumerable<string>> KeysAsync();

	/// <summary>
	/// Removes an item, if it exists.
	/// </summary>
	/// <param name="key">The key of the item.</param>
	Task RemoveItemAsync(string key);

	/// <summary>
	/// Removes several items. Keys without an item are skipped.
	/// </summary>
	/// <param name="keys">The keys of the items.</param>
	Task RemoveItemsAsync(IEnumerable<string> keys);

	/// <summary>
	/// Adds or replaces an item, serialized to JSON.
	/// </summary>
	/// <typeparam name="T">The type of the item.</typeparam>
	/// <param name="key">The key of the item.</param>
	/// <param name="data">The item, which cannot be <see langword="null"/>. Remove the item instead.</param>
	/// <remarks>
	/// The write fails when the storage of the browser is full or not available.
	/// </remarks>
	Task SetItemAsync<T>(string key, T data);

	/// <summary>
	/// Adds or replaces an item, serialized to JSON with source-generated type information.
	/// </summary>
	/// <typeparam name="T">The type of the item.</typeparam>
	/// <param name="key">The key of the item.</param>
	/// <param name="data">The item, which cannot be <see langword="null"/>. Remove the item instead.</param>
	/// <param name="typeInfo">The <see cref="JsonTypeInfo"/> for the <typeparamref name="T"/> type.</param>
	/// <remarks>
	/// The write fails when the storage of the browser is full or not available.
	/// </remarks>
	Task SetItemAsync<T>(string key, T data, JsonTypeInfo<T> typeInfo);

	/// <summary>
	/// Adds or replaces an item with a text, which is stored as it is.
	/// </summary>
	/// <param name="key">The key of the item.</param>
	/// <param name="data">The text, which cannot be <see langword="null"/>. Remove the item instead.</param>
	/// <remarks>
	/// The write fails when the storage of the browser is full or not available.
	/// </remarks>
	Task SetItemAsStringAsync(string key, string data);

}