using CyberNet.Domain.Entities;

namespace CyberNet.Application.DTOs;

public class IdentityDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public int ConnectionCount { get; set; }
}

public class CreateIdentityDto
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public class UpdateIdentityDto
{
    public string DisplayName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
}

public class NeuralLinkDto
{
    public Guid Id { get; set; }
    public Guid SenderId { get; set; }
    public Guid ReceiverId { get; set; }
    public NeuralLinkType LinkType { get; set; }
    public NeuralLinkStatus Status { get; set; }
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public IdentityDto? Sender { get; set; }
    public IdentityDto? Receiver { get; set; }
}

public class CreateNeuralLinkDto
{
    public Guid ReceiverId { get; set; }
    public NeuralLinkType LinkType { get; set; }
    public string? Message { get; set; }
}

public class UpdateNeuralLinkStatusDto
{
    public NeuralLinkStatus Status { get; set; }
}
