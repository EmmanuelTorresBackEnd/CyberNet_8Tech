using CyberNet.Application.Interfaces;
using CyberNet.Domain.Entities;
using CyberNet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CyberNet.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly CyberNetDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(CyberNetDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public virtual async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public virtual void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public virtual async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(T entity)
    {
        Update(entity);
        await SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(T entity)
    {
        Delete(entity);
        await SaveChangesAsync();
    }
}

public class IdentityRepository : Repository<Identity>, IIdentityRepository
{
    public IdentityRepository(CyberNetDbContext context) : base(context)
    {
    }

    public async Task<Identity?> GetByUsernameAsync(string username)
    {
        return await _context.Identities
            .FirstOrDefaultAsync(i => i.Username.ToLower() == username.ToLower());
    }

    public async Task<Identity?> GetByEmailAsync(string email)
    {
        return await _context.Identities
            .FirstOrDefaultAsync(i => i.Email.ToLower() == email.ToLower());
    }

    public async Task<IEnumerable<Identity>> GetConnectionsAsync(Guid identityId)
    {
        var sentLinks = await _context.NeuralLinks
            .Where(nl => nl.SenderId == identityId && nl.IsActive)
            .Select(nl => nl.Receiver)
            .ToListAsync();

        var receivedLinks = await _context.NeuralLinks
            .Where(nl => nl.ReceiverId == identityId && nl.IsActive)
            .Select(nl => nl.Sender)
            .ToListAsync();

        return sentLinks.Concat(receivedLinks.Where(r => r != null)).Distinct()!;
    }

    public async Task<bool> IsConnectedToAsync(Guid identityId, Guid targetId)
    {
        return await _context.NeuralLinks
            .AnyAsync(nl => 
                ((nl.SenderId == identityId && nl.ReceiverId == targetId) ||
                 (nl.SenderId == targetId && nl.ReceiverId == identityId)) 
                && nl.IsActive);
    }
}

public class NeuralLinkRepository : Repository<NeuralLink>, INeuralLinkRepository
{
    public NeuralLinkRepository(CyberNetDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<NeuralLink>> GetSentLinksAsync(Guid senderId)
    {
        return await _context.NeuralLinks
            .Include(nl => nl.Receiver)
            .Where(nl => nl.SenderId == senderId)
            .ToListAsync();
    }

    public async Task<IEnumerable<NeuralLink>> GetReceivedLinksAsync(Guid receiverId)
    {
        return await _context.NeuralLinks
            .Include(nl => nl.Sender)
            .Where(nl => nl.ReceiverId == receiverId)
            .ToListAsync();
    }

    public async Task<IEnumerable<NeuralLink>> GetActiveLinksAsync(Guid identityId)
    {
        return await _context.NeuralLinks
            .Include(nl => nl.Sender)
            .Include(nl => nl.Receiver)
            .Where(nl => 
                (nl.SenderId == identityId || nl.ReceiverId == identityId) 
                && nl.IsActive)
            .ToListAsync();
    }

    public async Task<NeuralLink?> GetConnectionAsync(Guid identityId1, Guid identityId2)
    {
        return await _context.NeuralLinks
            .Include(nl => nl.Sender)
            .Include(nl => nl.Receiver)
            .FirstOrDefaultAsync(nl => 
                ((nl.SenderId == identityId1 && nl.ReceiverId == identityId2) ||
                 (nl.SenderId == identityId2 && nl.ReceiverId == identityId1)));
    }

    public override async Task<NeuralLink?> GetByIdAsync(Guid id)
    {
        return await _context.NeuralLinks
            .Include(nl => nl.Sender)
            .Include(nl => nl.Receiver)
            .FirstOrDefaultAsync(nl => nl.Id == id);
    }
}
