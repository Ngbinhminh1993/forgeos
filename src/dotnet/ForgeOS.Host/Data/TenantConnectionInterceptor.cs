using System.Data.Common;
using ForgeOS.SharedKernel.Tenancy;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ForgeOS.Host.Data;

// 🚪 The doorman: every time EF opens a database connection, pin THIS request's
// company on it (session setting app.tenant_id). The RLS policies read that note.
internal sealed class TenantConnectionInterceptor(ITenantContext tenant) : DbConnectionInterceptor
{
    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        using var cmd = CreateSetTenantCommand(connection);
        cmd.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        await using var cmd = CreateSetTenantCommand(connection);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private DbCommand CreateSetTenantCommand(DbConnection connection)
    {
        var cmd = connection.CreateCommand();
        // false = keep it for this whole connection session. A parameter, never string-glued (no SQL injection).
        cmd.CommandText = "SELECT set_config('app.tenant_id', @tenant, false)";
        var p = cmd.CreateParameter();
        p.ParameterName = "tenant";
        p.Value = tenant.TenantId?.ToString() ?? "";   // no tenant -> "" -> NULL in the policy -> 0 rows
        cmd.Parameters.Add(p);
        return cmd;
    }
}