namespace PluginSdk.Tooling
{
    public class PluginSdkCorruptionException : Exception
    {
        public PluginSdkCorruptionException(string message) : base(message) { }
        public PluginSdkCorruptionException(string message, Exception inner) : base(message, inner) { }
    }
}
