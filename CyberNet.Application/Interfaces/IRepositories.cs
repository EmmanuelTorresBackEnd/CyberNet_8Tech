using CyberNet.Domain.Entities;

namespace CyberNet.Application.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<int> SaveChangesAsync();
}

public interface IIdentityRepository : IRepository<Identity>
{
    Task<Identity?> GetByUsernameAsync(string username);
    Task<Identity?> GetByEmailAsync(string email);
    Task<IEnumerable<Identity>> GetConnectionsAsync(Guid identityId);
    Task<bool> IsConnectedToAsync(Guid identityId, Guid targetId);
}

public interface INeuralLinkRepository : IRepository<NeuralLink>
{
    Task<IEnumerable<NeuralLink>> GetSentLinksAsync(Guid senderId);
    Task<IEnumerable<NeuralLink>> GetReceivedLinksAsync(Guid receiverId);
    Task<IEnumerable<NeuralLink>> GetActiveLinksAsync(Guid identityId);
    Task<NeuralLink?> GetConnectionAsync(Guid identityId1, Guid identityId2);
}
