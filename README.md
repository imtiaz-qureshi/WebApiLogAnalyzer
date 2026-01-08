# WebAPI Log Analyzer

A tool for analyzing web API logs to extract insights and identify patterns.

## Project Structure

- **src/WebApiLogAnalyzer.Core** - Core library containing log analysis logic
- **src/WebApiLogAnalyzer.Cli** - Command-line interface for the log analyzer
- **tests/WebApiLogAnalyzer.Tests** - Unit tests for the project

## Getting Started

### Prerequisites

- .NET 9.0 SDK

### Building the Project

```bash
dotnet build
```

### Running the CLI

```bash
dotnet run --project src/WebApiLogAnalyzer.Cli
```

### Running Tests

```bash
dotnet test
```

## Usage

The CLI tool analyzes web API logs and provides insights about request patterns, response times, and error rates.