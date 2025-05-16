using System.Collections;
using BurgerPanelDAL;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QRCoder;
using SkiaSharp;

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

    public Task<UserClass?> FindByNameWithOrganizationAsync(string name)
    {
        return _userRepository.FindByNameWithOrganizationAsync(name);
    }


    public virtual byte[] GenerateQrCode(string code)
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        if (request == null)
            throw new Exception("HttpContext is null");

        var url = $"{request.Scheme}://{request.Host}/SignUpPanelLid/{code}";

        using (var qrGenerator = new QRCodeGenerator())
        {
            using (var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q))
            {
                var moduleMatrix = qrCodeData.ModuleMatrix;
                return RenderQrCodeWithSkia(moduleMatrix);
            }
        }
    }

    public string GetUrlForView(string ViewRoute)
    {
        if(ViewRoute.Substring(0,1) == "/")
            ViewRoute = ViewRoute.Substring(1, ViewRoute.Length - 1);
        
        var request = _httpContextAccessor.HttpContext?.Request;
        return $"{request.Scheme}://{request.Host}/"+ViewRoute;
    }

    private byte[] RenderQrCodeWithSkia(List<BitArray> moduleMatrix, int pixelsPerModule = 20)
    {
        var moduleCount = moduleMatrix.Count;
        var quietZoneModules = 4;
        var totalSize = (moduleCount + 2 * quietZoneModules) * pixelsPerModule;

        using (var surface = SKSurface.Create(new SKImageInfo(totalSize, totalSize)))
        {
            var canvas = surface.Canvas;
            canvas.Clear(SKColors.White);

            using (var paint = new SKPaint())
            {
                paint.Color = SKColors.Black;
                for (var y = 0; y < moduleCount; y++)
                {
                    for (var x = 0; x < moduleCount; x++)
                    {
                        if (moduleMatrix[y][x])
                            canvas.DrawRect(
                                (x + quietZoneModules) * pixelsPerModule,
                                (y + quietZoneModules) * pixelsPerModule,
                                pixelsPerModule,
                                pixelsPerModule,
                                paint
                            );
                    }
                }
            }

            using (var image = surface.Snapshot())
            using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
            {
                return data.ToArray();
            }
        }
    }

    public Task<UserClass> GetUserByCode(Code code)
    {
        return _userRepository.GetUserByCode(code);
    }

    public Task<Roles> GetRoleByNameAsync(string panellid)
    {
        return _userRepository.ReadRoleByNameAsync(panellid);
    }

    public UserClass? GetUserById(string userId)
    {
        return _userRepository.ReadUserById(userId);
    }
}