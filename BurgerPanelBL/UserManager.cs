using BurgerPanelDAL;
using BurgerPanelDomain.User;

namespace BurgerPanelBL;

public class UserManager
{
    private readonly UserRepository _userRepository;

    public UserManager(BurgerPanelDbContext burgerPanelDbContext)
    {
        _userRepository = new UserRepository(burgerPanelDbContext);
    }

    public async Task<UserClass?> CheckCodeExists(string code)
    {
        return await _userRepository.CheckCodeExists(code);
    }
}