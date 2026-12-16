using Microsoft.EntityFrameworkCore;
using Npgsql;
using RemoteAccess.Domain.Services.Email;
using RemoteAccess.Infrastructure.Database;
using RemoteAccess.Domain.Repositories;

namespace RemoteAccess.Infrastructure.Data;

/// <summary>
/// Реализация Unit of Work для управления транзакциями
/// </summary>
public class UnitOfWork : Common.EntityFrameworkCore.Data.UnitOfWork
{
    public UnitOfWork(AppDbContext dbContext) : base(dbContext)
    {
    }
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Devices_OwnerId_RegistrationId" })
        {
            foreach (var entry in error.Entries) entry.State = EntityState.Detached;
            throw new DeviceRegistrationAlreadyExistsException();
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Users_Email" })
        {
            throw new EmailAlreadyRegisteredException();
        }
    }
}
