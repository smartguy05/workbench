using Workbench.Core.Models;

namespace Workbench.Core.Interfaces;

public interface ISettingsService
{
    AppSettings CurrentSettings { get; }
    Task<AppSettings> LoadAsync();
    Task SaveAsync(AppSettings settings);
    event EventHandler<AppSettings>? SettingsChanged;
}
