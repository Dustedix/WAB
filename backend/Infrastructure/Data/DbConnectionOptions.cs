namespace WAB.Backend.Infrastructure.Data;

public class DbConnectionOptions
{
    public string WabDb { get; set; } = string.Empty;
    public string SdmsDb { get; set; } = string.Empty;
    public int CommandTimeoutSeconds { get; set; } = 30;
    public int MaxRetryCount { get; set; } = 3;
    public int MaxRetryDelaySeconds { get; set; } = 5;
}
