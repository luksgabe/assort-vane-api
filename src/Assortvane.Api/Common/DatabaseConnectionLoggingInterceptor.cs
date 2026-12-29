using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Assortvane.Api.Common
{
    public class DatabaseConnectionLoggingInterceptor : DbConnectionInterceptor
    {
        private readonly ILogger<DatabaseConnectionLoggingInterceptor> _logger;

        public DatabaseConnectionLoggingInterceptor(ILogger<DatabaseConnectionLoggingInterceptor> logger)
        {
            _logger = logger;
        }

        public override void ConnectionFailed(DbConnection connection, ConnectionErrorEventData eventData)
        {
            LogFailure(connection, eventData.Exception);
            base.ConnectionFailed(connection, eventData);
        }

        public override Task ConnectionFailedAsync(
            DbConnection connection,
            ConnectionErrorEventData eventData,
            CancellationToken cancellationToken = default)
        {
            LogFailure(connection, eventData.Exception);
            return base.ConnectionFailedAsync(connection, eventData, cancellationToken);
        }

        private void LogFailure(DbConnection connection, Exception exception)
        {
            _logger.LogError(
                exception,
                "Database connection failed. DataSource: {DataSource} Database: {Database}",
                connection.DataSource,
                connection.Database);
        }
    }
}
