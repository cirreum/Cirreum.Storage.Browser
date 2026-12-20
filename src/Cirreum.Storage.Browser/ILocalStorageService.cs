namespace Cirreum.Storage;

/// <summary>
/// The local storage of the browser. It is shared by every tab of the site, and is kept when the
/// browser closes.
/// </summary>
public interface ILocalStorageService : IAsyncStorageService {

}