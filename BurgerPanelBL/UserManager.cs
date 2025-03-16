using BurgerPanelDAL;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QRCoder;

namespace BurgerPanelBL;

public class UserManager : UserManager<UserClass>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserRepository _userRepository;
    
    public UserManager(
        IUserStore<UserClass> store,
        IHttpContextAccessor httpContextAccessor,
        BurgerPanelDbContext dbContext,
        IOptions<IdentityOptions> optionsAccessor,
        IPasswordHasher<UserClass> passwordHasher,
        IEnumerable<IUserValidator<UserClass>> userValidators,
        IEnumerable<IPasswordValidator<UserClass>> passwordValidators,
        ILookupNormalizer keyNormalizer,
        IdentityErrorDescriber errors,
        IServiceProvider services,
        ILogger<UserManager<UserClass>> logger)
        : base(
            store,
            optionsAccessor,
            passwordHasher,
            userValidators,
            passwordValidators,
            keyNormalizer,
            errors,
            services,
            logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _userRepository = new UserRepository(dbContext);
    }

    public virtual Task<UserClass?> CheckCodeExists(string code)
    {
        return _userRepository.CheckCodeExists(code);
    }

    public virtual byte[] GenerateQrCode(string code)
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        if (request != null)
        {
            var url = $"{request.Scheme}://{request.Host}/loginWithCode/{code}";
            using (var qrGenerator = new QRCodeGenerator())
            {
                using (var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q))
                {
                    using (var qrCode = new PngByteQRCode(qrCodeData))
                    {
                        return qrCode.GetGraphic(20);
                    }
                }
            }
        }

        throw new Exception("HttpContext is null");
    }
}