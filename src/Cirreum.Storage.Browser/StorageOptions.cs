namespace Cirreum.Storage;

using System.Text.Json;

/// <summary>
/// Options for browser storage.
/// </summary>
public class StorageOptions {

	/// <summary>
	/// Gets or sets the options items are serialized with.
	/// </summary>
	/// <remarks>
	/// Defaults to <see cref="JsonSerializerOptions.Default"/>, which is read-only. Assign a new
	/// instance to change a setting.
	/// </remarks>
	public JsonSerializerOptions JsonSerializerOptions { get; set; } = JsonSerializerOptions.Default;

}