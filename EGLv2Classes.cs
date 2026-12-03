using System.Text.Json.Serialization;

namespace EricLauncher
{
    // this is incomplete! :(
    public class EGLv2InstallInfo
    {
        public string? installationId { get; set; }
        public bool complete { get; set; }
        public bool deleted { get; set; }
        public string? dir { get; set; }
        public string? platform { get; set; }
        [JsonPropertyName("namespace")]
        public string? @namespace { get; set; }
        public string? itemId { get; set; }
        public string? artifactId { get; set; }
        public string? version { get; set; }
        public string[]? tags { get; set; }
        public string? launchCommand { get; set; }
        public string? launchExecutable { get; set; }
        public DateTime writtenAt { get; set; }
    }
}
