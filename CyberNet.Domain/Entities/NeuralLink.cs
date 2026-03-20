namespace CyberNet.Domain.Entities;

public enum NeuralLinkType
{
    Connection = 1,
    Follow = 2,
    Collaboration = 3,
    Partnership = 4
}

public enum NeuralLinkStatus
{
    Pending = 1,
    Active = 2,
    Inactive = 3,
    Blocked = 4
}

public class NeuralLink
{
    public Guid Id { get; private set; }
    public Guid SenderId { get; private set; }
    public Guid ReceiverId { get; private set; }
    public NeuralLinkType LinkType { get; private set; }
    public NeuralLinkStatus Status { get; private set; }
    public string Message { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? AcceptedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    
    // Navigation properties
    public Identity? Sender { get; private set; }
    public Identity? Receiver { get; private set; }

    private NeuralLink() { }

    public NeuralLink(Guid senderId, Guid receiverId, NeuralLinkType linkType, string message = "")
    {
        Id = Guid.NewGuid();
        SenderId = senderId;
        ReceiverId = receiverId;
        LinkType = linkType;
        Status = NeuralLinkStatus.Pending;
        Message = message;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        
        if (senderId == receiverId)
            throw new ArgumentException("Cannot create a neural link to yourself");
    }

    // EF Core constructor for seeding
    protected NeuralLink(Guid id, Guid senderId, Guid receiverId, NeuralLinkType linkType, NeuralLinkStatus status, string message, DateTime createdAt, DateTime? acceptedAt, DateTime updatedAt)
    {
        Id = id;
        SenderId = senderId;
        ReceiverId = receiverId;
        LinkType = linkType;
        Status = status;
        Message = message;
        CreatedAt = createdAt;
        AcceptedAt = acceptedAt;
        UpdatedAt = updatedAt;
    }

    public void Accept()
    {
        if (Status != NeuralLinkStatus.Pending)
            throw new InvalidOperationException("Only pending links can be accepted");
            
        Status = NeuralLinkStatus.Active;
        AcceptedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject()
    {
        if (Status != NeuralLinkStatus.Pending)
            throw new InvalidOperationException("Only pending links can be rejected");
            
        Status = NeuralLinkStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (Status == NeuralLinkStatus.Blocked)
            throw new InvalidOperationException("Blocked links cannot be deactivated");
            
        Status = NeuralLinkStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reactivate()
    {
        if (Status != NeuralLinkStatus.Inactive)
            throw new InvalidOperationException("Only inactive links can be reactivated");
            
        Status = NeuralLinkStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(NeuralLinkStatus newStatus)
    {
        if (Status == newStatus)
            return;

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

        if (newStatus == NeuralLinkStatus.Active && Status == NeuralLinkStatus.Pending)
        {
            AcceptedAt = DateTime.UtcNow;
        }
    }

    public void Block()
    {
        Status = NeuralLinkStatus.Blocked;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Unblock()
    {
        if (Status != NeuralLinkStatus.Blocked)
            throw new InvalidOperationException("Only blocked links can be unblocked");
            
        Status = NeuralLinkStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateMessage(string message)
    {
        Message = message;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsActive => Status == NeuralLinkStatus.Active;
    public bool IsPending => Status == NeuralLinkStatus.Pending;
    public bool IsBlocked => Status == NeuralLinkStatus.Blocked;
    
    public bool IsParticipant(Guid identityId)
    {
        return SenderId == identityId || ReceiverId == identityId;
    }

    public Guid GetOtherParticipant(Guid currentIdentityId)
    {
        if (!IsParticipant(currentIdentityId))
            throw new ArgumentException("Identity is not a participant in this neural link");
            
        return SenderId == currentIdentityId ? ReceiverId : SenderId;
    }

    public bool CanAccept(Guid identityId)
    {
        return Status == NeuralLinkStatus.Pending && ReceiverId == identityId;
    }

    public bool CanModify(Guid identityId)
    {
        return SenderId == identityId && (Status == NeuralLinkStatus.Pending || Status == NeuralLinkStatus.Active);
    }
}
