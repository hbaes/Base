using Base.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Base.Tests.Logging;

public class LogLeaveTests
{
    private readonly ListLogger _logger = new();

    [Fact]
    public void LogLeave_NullErgebnis_WirftNichtUndProtokolliert()
    {
        var result = _logger.LogLeave<string?>("Methode", null);

        Assert.Null(result);
        Assert.Equal("<----- 'Methode()' Result <Null>: ''", Assert.Single(_logger.Messages));
    }

    [Fact]
    public void LogLeave_Wert_GibtErgebnisZurueckUndProtokolliert()
    {
        var result = _logger.LogLeave("Methode", 42);

        Assert.Equal(42, result);
        Assert.Equal("<----- 'Methode()' Result <Int32>: '42'", Assert.Single(_logger.Messages));
    }

    [Fact]
    public void LogLeave_ILogReturnValue_VerwendetLogReturnValue()
    {
        _logger.LogLeave("Methode", new ReturnValue());

        Assert.Equal("<----- 'Methode()' Result <ReturnValue>: 'eigener Text'", Assert.Single(_logger.Messages));
    }

    [Theory]
    [InlineData("Hallo", "Hallo")]
    [InlineData(null, "")]
    public void LogLeave_OkObjectResult_ProtokolliertValue(string? value, string expected)
    {
        _logger.LogLeave("Methode", new OkObjectResult(value));

        Assert.Equal($"<----- 'Methode()' Result <OkObjectResult>: '{expected}'", Assert.Single(_logger.Messages));
    }

    private sealed class ReturnValue : ILogReturnValue
    {
        public string LogReturnValue() => "eigener Text";
    }

    /// <summary>
    /// Sammelt die formatierten Meldungen.
    /// </summary>
    private sealed class ListLogger : ILogger
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Messages.Add(formatter(state, exception));
    }
}
