namespace CyberNet.Domain.Entities;

public class Identity
{
    public Guid Id { get; private set; }
    public string Username { get; private set; }
    public string Email { get; private set; }
    public string DisplayName { get; private set; }
    public string AvatarUrl { get; private set; } = string.Empty;
    public string Bio { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public bool IsActive { get; private set; }
    
    // Navigation properties
    private readonly List<NeuralLink> _sentLinks = new();
    private readonly List<NeuralLink> _receivedLinks = new();
    
    public IReadOnlyCollection<NeuralLink> SentLinks => _sentLinks.AsReadOnly();
    public IReadOnlyCollection<NeuralLink> ReceivedLinks => _receivedLinks.AsReadOnly();

    private Identity() { }

    public Identity(string username, string email, string displayName)
    {
        Id = Guid.NewGuid();
        Username = username?.ToLowerInvariant() ?? throw new ArgumentNullException(nameof(username));
        Email = email?.ToLowerInvariant() ?? throw new ArgumentNullException(nameof(email));
        DisplayName = displayName ?? throw new ArgumentNullException(nameof(displayName));
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    // EF Core constructor for seeding
    protected Identity(Guid id, string username, string email, string displayName, string avatarUrl, string bio, DateTime createdAt, DateTime updatedAt, bool isActive)
    {
        Id = id;
        Username = username;
        Email = email;
        DisplayName = displayName;
        AvatarUrl = avatarUrl;
        Bio = bio;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        IsActive = isActive;
    }

    public void UpdateProfile(string displayName, string bio = "", string avatarUrl = "")
    {
        DisplayName = displayName ?? throw new ArgumentNullException(nameof(displayName));
        Bio = bio;
        AvatarUrl = avatarUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateEmail(string email)
    {
        Email = email?.ToLowerInvariant() ?? throw new ArgumentNullException(nameof(email));
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddSentLink(NeuralLink neuralLink)
    {
        if (neuralLink == null) throw new ArgumentNullException(nameof(neuralLink));
        if (neuralLink.SenderId != Id) throw new ArgumentException("Link must be sent by this identity");
        
        _sentLinks.Add(neuralLink);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddReceivedLink(NeuralLink neuralLink)
    {
        if (neuralLink == null) throw new ArgumentNullException(nameof(neuralLink));
        if (neuralLink.ReceiverId != Id) throw new ArgumentException("Link must be received by this identity");
        
        _receivedLinks.Add(neuralLink);
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsConnectedTo(Guid identityId)
    {
        return _sentLinks.Any(l => l.ReceiverId == identityId && l.IsActive) ||
               _receivedLinks.Any(l => l.SenderId == identityId && l.IsActive);
    }

    public int GetConnectionCount()
    {
        return _sentLinks.Count(l => l.IsActive) + _receivedLinks.Count(l => l.IsActive);
    }
}
