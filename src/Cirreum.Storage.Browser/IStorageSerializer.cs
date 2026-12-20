namespace Cirreum.Storage;

using System.Text.Json.Serialization.Metadata;

/// <summary>
/// Converts the items of an <see cref="IAsyncStorageService"/> to and from JSON.
/// </summary>
public interface IStorageSerializer {

	/// <summary>
	/// Serializes an object to JSON.
	/// </summary>
	/// <typeparam name="T">The type of the object.</typeparam>
	/// <param name="obj">The object to serialize.</param>
	/// <returns>The JSON text.</returns>
	string Serialize<T>(T obj);

	/// <summary>
	/// Serializes an object to JSON with source-generated type information.
	/// </summary>
	/// <typeparam name="T">The type of the object.</typeparam>
	/// <param name="obj">The object to serialize.</param>
	/// <param name="typeInfo">The <see cref="JsonTypeInfo"/> for the <typeparamref name="T"/> type.</param>
	/// <returns>The JSON text.</returns>
	string Serialize<T>(T obj, JsonTypeInfo<T> typeInfo);

	/// <summary>
	/// Deserializes an object from JSON.
	/// </summary>
	/// <typeparam name="T">The type of the object.</typeparam>
	/// <param name="text">The JSON text.</param>
	/// <returns>The object, or <see langword="null"/> when the text is the JSON value <c>null</c>.</returns>
	/// <exception cref="System.Text.Json.JsonException">The text is not a <typeparamref name="T"/>.</exception>
	T? Deserialize<T>(string text);

	/// <summary>
	/// Deserializes an object from JSON with source-generated type information.
	/// </summary>
	/// <typeparam name="T">The type of the object.</typeparam>
	/// <param name="text">The JSON text.</param>
	/// <param name="typeInfo">The <see cref="JsonTypeInfo"/> for the <typeparamref name="T"/> type.</param>
	/// <returns>The object, or <see langword="null"/> when the text is the JSON value <c>null</c>.</returns>
	/// <exception cref="System.Text.Json.JsonException">The text is not a <typeparamref name="T"/>.</exception>
	T? Deserialize<T>(string text, JsonTypeInfo<T> typeInfo);

}