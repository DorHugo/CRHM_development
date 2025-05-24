                                                                                                                                             
/*namespace BurgerPanelUI_MVC.Services;

using Google.Cloud.SecretManager.V1;

namespace BurgerPanelUI_MVC.Services;

public static class SecretManagerService
{
    public static async Task<string> GetSecretAsync(string secretName)
    {
        var projectId = Environment.GetEnvironmentVariable("GCloud__ProjectId");
        var client = await SecretManagerServiceClient.CreateAsync();
        var secretVersionName = new SecretVersionName(projectId, secretName, "latest");

        var result = await client.AccessSecretVersionAsync(secretVersionName);
        return result.Payload.Data.ToStringUtf8();
    }
}*/