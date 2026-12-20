namespace Cirreum.Storage;

/// <summary>
/// The session storage of the browser. Each tab has its own, which is kept when the page reloads and
/// is gone when the tab closes.
/// </summary>
public interface ISessionStorageService : IAsyncStorageService {

}