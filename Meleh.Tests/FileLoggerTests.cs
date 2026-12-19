using Meleh.UI.Middleware;
using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Xunit;

namespace Meleh.Tests;

public class FileLoggerTests
{
    private sealed class RecordingSink : ILogEventSink
    {
        public List<LogEvent> Events { get; } = new();
        public void Emit(LogEvent logEvent) => Events.Add(logEvent);
    }

    [Theory]
    [InlineData(200, false)]
    [InlineData(204, false)]
    [InlineData(299, false)]
    [InlineData(300, true)]
    [InlineData(302, true)]
    [InlineData(404, true)]
    [InlineData(500, true)]
    public async Task LogsOnlyResponsesOutside2xx(int status, bool expected)
    {
        var sink = new RecordingSink();
        using var logger = new LoggerConfiguration().WriteTo.Sink(sink).CreateLogger();
        var context = new DefaultHttpContext();
        context.Request.Path = "/test-path";
        var middleware = new FileLogger(c => { c.Response.StatusCode = status; return Task.CompletedTask; }, logger);
        await middleware.Invoke(context);
        if (!expected) Assert.Empty(sink.Events);
        else
        {
            var logEvent = Assert.Single(sink.Events);
            Assert.Equal(status, ((ScalarValue)logEvent.Properties["StatusCode"]).Value);
            Assert.Contains("/test-path", logEvent.RenderMessage());
        }
    }

    [Fact]
    public async Task ExceptionIsLoggedAs500AndRethrown()
    {
        var sink = new RecordingSink();
        using var logger = new LoggerConfiguration().WriteTo.Sink(sink).CreateLogger();
        var middleware = new FileLogger(_ => throw new InvalidOperationException("test"), logger);
        await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.Invoke(new DefaultHttpContext()));
        Assert.Equal(500, ((ScalarValue)Assert.Single(sink.Events).Properties["StatusCode"]).Value);
    }
}
