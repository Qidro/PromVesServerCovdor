using PromVesServer;
using PromVesServer.Service;
using PromVesServerCovdor.Models;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddWindowsService();

var scaleConfiguration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile(
        "ConfigPort.json",
        optional: false,
        reloadOnChange: true)
    .Build();

var boardConfiguration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile(
        "ConfigPortBoard.json",
        optional: false,
        reloadOnChange: true)
    .Build();

// Конфигурация COM-портов весов
builder.Services.Configure<ScalePortSettings>(
    scaleConfiguration);

// Конфигурация COM-портов табло
builder.Services.Configure<BoardPortSettings>(
    boardConfiguration);

// Сервис
builder.Services.AddHostedService<ScaleServer>();

// Общий сервис хранения данных
builder.Services.AddSingleton<CounterStorageService>();

var host = builder.Build();

host.Run();