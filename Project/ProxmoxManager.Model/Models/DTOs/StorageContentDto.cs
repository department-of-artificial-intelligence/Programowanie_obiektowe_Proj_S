using System.Text.Json.Serialization;

namespace ProxmoxManager.Model.Models.DTOs;

public class StorageContentDto
{
    [JsonPropertyName("vmid")]
    public int? VmId { get; set; }
    [JsonPropertyName("volid")]
    public string VolumeId { get; set; } = string.Empty;
    [JsonPropertyName("content")]
    public string ContentType { get; set; } = string.Empty;
    [JsonPropertyName("size")]
    public long SizeBytes { get; set; }

    public int SizeGb => (int)(SizeBytes / (1024L * 1024 * 1024));
}