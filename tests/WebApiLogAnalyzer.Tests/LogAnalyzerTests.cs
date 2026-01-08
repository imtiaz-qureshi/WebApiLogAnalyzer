using WebApiLogAnalyzer.Core;
using Xunit;

namespace WebApiLogAnalyzer.Tests;

public class LogAnalyzerTests
{
    [Fact]
    public void AnalyzeLogs_ShouldReturnResult()
    {
        // Arrange
        var analyzer = new LogAnalyzer();
        var logContent = "test log content";

        // Act
        var result = analyzer.AnalyzeLogs(logContent);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Log analysis complete", result);
    }
}