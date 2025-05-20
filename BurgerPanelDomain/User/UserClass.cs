using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Organization;
using Microsoft.AspNetCore.Identity;

namespace BurgerPanelDomain.User;

public sealed class UserClass : IdentityUser
{
    public UserClass(string userName, string id, Role role, 
        bool isActive, string email, string personalCode, Roles roles) : base(userName)
    {
        Roles = roles;
        Role = role;
        IsActive = isActive;
        Id = id;
        UserName = userName;
        Email = email;
        PersonalCode = personalCode;
    }

    public UserClass()
    {
        TenantId = "Default";
    }

    public UserClass(Role role, bool isActive, Roles roles, string tenantId)
    {
        Roles = roles;
        Id = Guid.NewGuid().ToString();
        Role = role;
        IsActive = isActive;
        TenantId = tenantId;
    }

    [Key] public override string Id { get; set; }

    [Required] public Role Role { get; set; }

    public bool IsActive { get; set; } = true;
    
    public Roles Roles { get; set; }
    public string? PersonalCode { get; set; }

    public DateOnly BirthDate { get; set; }

    public OrganizationUser? Organization { get; set; }

    [Required] public string TenantId { get; set; }
}