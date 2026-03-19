using System.Data;

namespace Shared.Database;

/// <summary>
/// Фабрика подключения.
/// </summary>
public interface IDbConnectionFactory
{
  /// <summary>
  /// Создать.
  /// </summary>
  /// <returns>.</returns>
  IDbConnection CreateConnection();
}
