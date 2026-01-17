using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace PluginSdkTooling
{
    internal static class SdkValidator
    {
        private const string RepoApi = "https://api.github.com/repos/cruzengine/pluginsdk/releases/latest";

        public static string? GetSdkPath()
        {
            string? envPath = Environment.GetEnvironmentVariable("CRUZ_PLUGIN_SDK");
            if (!string.IsNullOrEmpty(envPath) && Directory.Exists(envPath))
                return envPath;

            string cliDir = AppContext.BaseDirectory;
            string relativeSdk = Path.GetFullPath(Path.Combine(cliDir, "plugin-sdk"));
            if (Directory.Exists(relativeSdk))
                return relativeSdk;

            return null;
        }

        public static bool IsSdkAvailable()
        {
            return GetSdkPath() != null;
        }

        public static async Task<string> DownloadSdkAsync()
        {
            string cliDir = AppContext.BaseDirectory;
            string targetDir = Path.GetFullPath(Path.Combine(cliDir, "..", "plugin-sdk"));
            Directory.CreateDirectory(targetDir);

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", "CruzCli");

            Console.WriteLine("Downloading latest Plugin SDK from GitHub...");

            string json = await httpClient.GetStringAsync(RepoApi);
            using var doc = JsonDocument.Parse(json);
            var assets = doc.RootElement.GetProperty("assets");
            string? downloadUrl = null;

            foreach (var asset in assets.EnumerateArray())
            {
                if (asset.GetProperty("name").GetString()!.EndsWith("PluginSdk.zip"))
                {
                    downloadUrl = asset.GetProperty("browser_download_url").GetString();
                    break;
                }
            }

            if (downloadUrl == null)
                throw new Exception("Could not find PluginSdk.zip in latest release.");

            string zipFile = Path.Combine(targetDir, "PluginSdk.zip");
            using (var response = await httpClient.GetAsync(downloadUrl))
            {
                response.EnsureSuccessStatusCode();
                using (var fs = new FileStream(zipFile, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    await response.Content.CopyToAsync(fs);
                }
            }

            string extractDir = Path.Combine(targetDir, "sdk");
            if (Directory.Exists(extractDir))
                Directory.Delete(extractDir, true);

            ZipFile.ExtractToDirectory(zipFile, extractDir);
            File.Delete(zipFile);

            Console.WriteLine($"Plugin SDK installed to: {extractDir}");
            return extractDir;
        }
    }
}
