using BurgerPanelDAL;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using QRCoder;

namespace BurgerPanelBL;

public class UserManager
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserRepository _userRepository;

    public UserManager(BurgerPanelDbContext burgerPanelDbContext,IHttpContextAccessor httpContextAccessor )
    {
        _httpContextAccessor = httpContextAccessor;
        _userRepository = new UserRepository(burgerPanelDbContext);
    }

    public Task<UserClass?> CheckCodeExists(string code)
    {
        return _userRepository.CheckCodeExists(code);
    }

    public byte[] GenerateQrCode(string code)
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
        else
        {
            throw new Exception("HttpContext is null");
        }
    }
}