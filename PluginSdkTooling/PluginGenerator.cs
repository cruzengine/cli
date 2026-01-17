using PluginSdkTooling;
using System;
using System.IO;
using System.Threading.Tasks;

namespace PluginSdk.Tooling
{
    public static class PluginGenerator
    {
        public static async Task GeneratePluginAsync(string pluginName, string outputDirectory)
        {
            if (string.IsNullOrWhiteSpace(pluginName))
                throw new ArgumentException("Plugin name cannot be empty", nameof(pluginName));

            string? sdkPath = SdkValidator.GetSdkPath();
            if (sdkPath == null)
            {
                try
                {
                    sdkPath = await SdkValidator.DownloadSdkAsync();
                }
                catch (Exception ex)
                {
                    throw new PluginSdkCorruptionException("Failed to download Plugin SDK.", ex);
                }
            }

            string templateDirectory = Path.Combine(sdkPath, "template");
            if (!Directory.Exists(templateDirectory))
                throw new PluginSdkCorruptionException($"Template directory not found inside Plugin SDK: {templateDirectory}");

            string pluginDir = Path.Combine(outputDirectory, pluginName);
            if (Directory.Exists(pluginDir))
                throw new InvalidOperationException($"Directory {pluginDir} already exists");

            Directory.CreateDirectory(pluginDir);
            Directory.CreateDirectory(Path.Combine(pluginDir, "src"));
            Directory.CreateDirectory(Path.Combine(pluginDir, "include", pluginName));

            CopyAndReplace(Path.Combine(templateDirectory, "Plugin.h.in"),
                           Path.Combine(pluginDir, "include", pluginName, pluginName + ".h"),
                           pluginName);

            CopyAndReplace(Path.Combine(templateDirectory, "Plugin.cpp.in"),
                           Path.Combine(pluginDir, "src", pluginName + ".cpp"),
                           pluginName);

            CopyAndReplace(Path.Combine(templateDirectory, "CMakeLists.txt.in"),
                           Path.Combine(pluginDir, "CMakeLists.txt"),
                           pluginName);

            CopyAndReplace(Path.Combine(templateDirectory, "plugin.json.in"),
                           Path.Combine(pluginDir, "plugin.json"),
                           pluginName);
        }

        private static void CopyAndReplace(string sourceFile, string destinationFile, string pluginName)
        {
            if (!File.Exists(sourceFile))
                throw new PluginSdkCorruptionException($"Template file not found: {sourceFile}");

            string content;
            try
            {
                content = File.ReadAllText(sourceFile);
            }
            catch (Exception ex)
            {
                throw new PluginSdkCorruptionException($"Failed to read template file: {sourceFile}", ex);
            }

            content = content.Replace("{{PLUGIN_NAME}}", pluginName);

            string destDir = Path.GetDirectoryName(destinationFile)!;
            if (!Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);

            try
            {
                File.WriteAllText(destinationFile, content);
            }
            catch (Exception ex)
            {
                throw new PluginSdkCorruptionException($"Failed to write file: {destinationFile}", ex);
            }
        }
    }
}
