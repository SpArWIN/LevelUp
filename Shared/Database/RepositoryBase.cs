using Dapper;
using Shared.UnitOfWork;

namespace Shared.Database;

public abstract class RepositoryBase
{
    private readonly IUnitOfWork _unitOfWork;

    protected RepositoryBase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Выполнить запрос.
    /// </summary>
    /// <param name="sql">SQL запрос.</param>
    /// <param name="parameters">Дополнительные параметры.</param>
    /// <typeparam name="T">Тип.</typeparam>
    /// <returns>.</returns>
    protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null)
    {
        return await _unitOfWork.Connection.QueryAsync<T>(
          sql,
          parameters,
          _unitOfWork.Transaction
        );
    }

    /// <summary>
    /// Получить первый или дефолтный элемент.
    /// </summary>
    /// <param name="sql">Запрос.</param>
    /// <param name="parameters">Параметры.</param>
    /// <typeparam name="T">Тип.</typeparam>
    /// <returns></returns>
    protected async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null)
    {
        return await _unitOfWork.Connection.QueryFirstOrDefaultAsync<T>(sql, parameters, _unitOfWork.Transaction);
    }

    /// <summary>
    /// Выполнить запрос, возвращая число.
    /// </summary>
    /// <param name="sql">Запрос.</param>
    /// <param name="parameters">Параметры.</param>
    /// <returns>Int.</returns>
    protected async Task<int> ExecuteAsync(string sql, object? parameters = null)
    {
        return await _unitOfWork.Connection.ExecuteAsync(
            sql,
            parameters,
            _unitOfWork.Transaction
        );
    }



}
