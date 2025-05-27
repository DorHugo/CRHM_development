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

public sealed class UserManager(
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
    : UserManager<UserClass>(store,
        optionsAccessor,
        passwordHasher,
        userValidators,
        passwordValidators,
        keyNormalizer,
        errors,
        services,
        logger)
{
    private readonly UserRepository _userRepository = new(dbContext);

    public Task<UserClass?> FindByNameWithOrganizationAsync(string name)
    {
        return _userRepository.FindByNameWithOrganizationAsync(name);
    }


    public byte[] GenerateQrCode(string code)
    {
        var request = httpContextAccessor.HttpContext?.Request;
        if (request == null)
            throw new Exception("HttpContext is null");

        var url = $"{request.Scheme}://{request.Host}/SignUpPanelLid/{code}";

        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        var moduleMatrix = qrCodeData.ModuleMatrix;
        return RenderQrCodeWithSkia(moduleMatrix);
    }

    public string GetUrlForView(string viewRoute)
    {
        if (viewRoute.Substring(0, 1) == "/")
            viewRoute = viewRoute.Substring(1, viewRoute.Length - 1);

        var request = httpContextAccessor.HttpContext?.Request;
        if (request == null)
        {
            return string.Empty;
        }
        return $"{request.Scheme}://{request.Host}/" + viewRoute;
    }

    private byte[] RenderQrCodeWithSkia(List<BitArray> moduleMatrix, int pixelsPerModule = 20)
    {
        var moduleCount = moduleMatrix.Count;
        var quietZoneModules = 4;
        var totalSize = (moduleCount + 2 * quietZoneModules) * pixelsPerModule;

        using var surface = SKSurface.Create(new SKImageInfo(totalSize, totalSize));
        var canvas = surface.Canvas;
        canvas.Clear(SKColors.White);

        using (var paint = new SKPaint())
        {
            paint.Color = SKColors.Black;
            for (var y = 0; y < moduleCount; y++)
            for (var x = 0; x < moduleCount; x++)
                if (moduleMatrix[y][x])
                    canvas.DrawRect(
                        (x + quietZoneModules) * pixelsPerModule,
                        (y + quietZoneModules) * pixelsPerModule,
                        pixelsPerModule,
                        pixelsPerModule,
                        paint
                    );
        }

        using (var image = surface.Snapshot())
        using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
        {
            return data.ToArray();
        }
    }

    public Task<UserClass?> GetUserByCode(Code code)
    {
        return _userRepository.ReadUserByCodeAsync(code);
    }

    public Task<Roles> GetPanelLidRoleAsync()
    {
        return _userRepository.ReadRoleByNameAsync();
    }

    public Task<IEnumerable<UserClass>> GetAllNonAdminUsers()
    {
        return _userRepository.ReadAllNonAdminUsersAsync();
    }
}