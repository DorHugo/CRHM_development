using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;

namespace BurgerPanelDomain.Ticket;

public class Ticket
{
    public Ticket(string subject, string description, string name, string email, string phone, DateTime createdDate, DateTime? assignedDate, DateTime? closedDate, TicketStatus status, TicketPriority priority, string assignedToUserId, UserClass assignedToUser, string adminNotes)
    {
        Id = Guid.NewGuid();
        Subject = subject;
        Description = description;
        Name = name;
        Email = email;
        Phone = phone;
        CreatedDate = createdDate;
        AssignedDate = assignedDate;
        ClosedDate = closedDate;
        Status = status;
        Priority = priority;
        AssignedToUserId = assignedToUserId;
        AssignedToUser = assignedToUser;
        AdminNotes = adminNotes;
    }

    public Ticket()
    {
        Id = Guid.NewGuid();
    }
    
    [Key]
    [Required]
    public Guid Id { get; set; }
        
    [Required]
    [StringLength(200)]
    public string Subject { get; set; }
        
    [Required]
    [StringLength(2000)]
    public string Description { get; set; }
        
    [Required]
    [StringLength(100)]
    public string Name { get; set; }
        
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; }
        
    [StringLength(20)]
    public string? Phone { get; set; }
        
    public DateTime CreatedDate { get; set; }
        
    public DateTime? AssignedDate { get; set; }
        
    public DateTime? ClosedDate { get; set; }
        
    public TicketStatus Status { get; set; }
        
    public TicketPriority Priority { get; set; }
        
    public string? AssignedToUserId { get; set; }
        
    public UserClass? AssignedToUser { get; set; }
        
    [StringLength(1000)]
    public string? AdminNotes { get; set; }
    
    /// <summary>
    /// How confident the AI was, from 0.0 to 1.0.
    /// </summary>
    public decimal? SentimentScore { get; set; }
    
    /// <summary>
    /// The brief explanation the AI gave for its priority choice.
    /// </summary>
    [StringLength(500)]
    public string? SentimentExplanation { get; set; }
}