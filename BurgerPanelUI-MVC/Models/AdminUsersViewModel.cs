namespace BurgerPanelUI_MVC.Models;

public class AdminUsersViewModel
{
    public AdminUsersViewModel()
    {
    }

    public AdminUsersViewModel(string searchTerm, int currentPage, int pageSize, int totalUsers, int totalPages)
    {
        SearchTerm = searchTerm;
        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalUsers = totalUsers;
        TotalPages = totalPages;
    }

    public List<UserViewModel> Users { get; set; } = new();
    public string SearchTerm { get; set; } = "";
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalUsers { get; set; }
    public int TotalPages { get; set; }
}

public class UserViewModel
{
    public UserViewModel()
    {
    }

    public UserViewModel(string id, string userName, string email, string phoneNumber, bool emailConfirmed,
        bool phoneNumberConfirmed, DateTimeOffset? lockoutEnd, int accessFailedCount, bool twoFactorEnabled)
    {
        Id = id;
        UserName = userName;
        Email = email;
        PhoneNumber = phoneNumber;
        EmailConfirmed = emailConfirmed;
        PhoneNumberConfirmed = phoneNumberConfirmed;
        LockoutEnd = lockoutEnd;
        AccessFailedCount = accessFailedCount;
        TwoFactorEnabled = twoFactorEnabled;
    }

    public string Id { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public int AccessFailedCount { get; set; }
    public bool TwoFactorEnabled { get; set; }

    public bool IsSuspended => LockoutEnd.HasValue && LockoutEnd > DateTimeOffset.UtcNow;
}