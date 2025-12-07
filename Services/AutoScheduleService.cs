using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;

namespace WebApplication1.Services
{
    public class AutoScheduleService : BackgroundService
    {

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ScheduleSettings _settings;
        public AutoScheduleService(IServiceScopeFactory scopeFactory, IOptions<ScheduleSettings> settings)
        {
            _settings = settings.Value;
            _scopeFactory = scopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            string type = "Playlist";
            while (!stoppingToken.IsCancellationRequested)
            {
                int retryCount = 0;

                while (retryCount < _settings.MaxRetryAttempts && !stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        using var scope = _scopeFactory.CreateScope();
                        break;
                    }
                    catch (Exception ex)
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var Logs = scope.ServiceProvider.GetRequiredService<LogService>();
                        await Logs.LogsInfo(new Models.Cls_Logs { error_message = ex.ToString(),type=type,spmode=0 });
                        retryCount++;
                        if (retryCount == _settings.MaxRetryAttempts)
                        {
                            break;
                        }
                        int delay = _settings.EnableExponentialBackoff
                            ? (int)Math.Pow(_settings.RetryDelaySeconds, retryCount)
                            : _settings.RetryDelaySeconds;
                        await Task.Delay(TimeSpan.FromSeconds(delay), stoppingToken);
                    }
                }
                await Task.Delay(TimeSpan.FromMinutes(_settings.IntervalMinutes), stoppingToken);
            }
        }
    }
}
public class ScheduleSettings
{
    public int IntervalMinutes { get; set; }
    public int MaxRetryAttempts { get; set; }
    public int RetryDelaySeconds { get; set; }
    public bool EnableExponentialBackoff { get; set; }
}
