using BurgerPanelBL.Settings;
using BurgerPanelDAL;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.Extensions.Options;
using QRCoder;

namespace BurgerPanelBL;

public class UserManager
{
    private readonly IAppSettings _appSettings;
    private readonly UserRepository _userRepository;

    public UserManager(BurgerPanelDbContext burgerPanelDbContext, IOptions<AppSettings> appSettings)
    {
        _userRepository = new UserRepository(burgerPanelDbContext);
        _appSettings = appSettings.Value;
    }

    public Task<UserClass?> CheckCodeExists(string code)
    {
        return _userRepository.CheckCodeExists(code);
    }

    public byte[] GenerateQrCode(string code)
    {
        var url = $"{_appSettings.BaseUrl}/Home/LoginWithCode/${code}";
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
}