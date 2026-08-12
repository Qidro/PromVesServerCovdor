using Microsoft.Extensions.Options;
using PromVesServer.Models;
using PromVesServer.Service;
using PromVesServerCovdor.Models;
using PromVesServerCovdor.Service;
using System.Reflection.PortableExecutable;

namespace PromVesServer
{
    public class ScaleServer : BackgroundService
    {
        private readonly ScalePortSettings _scaleSettings;
        private readonly BoardPortSettings _boardSettings;
        private readonly ILogger<ScaleServer> _logger;
        private readonly ILoggerFactory _loggerFactory;
        //общий обьект для других классов, отвечает за сохранение данных с com портов
        private readonly CounterStorageService _storage;

        public ScaleServer(IOptions<ScalePortSettings> scaleSettings, IOptions<BoardPortSettings> boardSettings, ILogger<ScaleServer> logger, ILoggerFactory loggerFactory, CounterStorageService storage)
        {
            _scaleSettings = scaleSettings.Value;
            _boardSettings = boardSettings.Value;
            _logger = logger;
            _loggerFactory = loggerFactory;
            _storage = storage;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            //сохраняем конфигурацию каждого com порта для весов
            var ports = _scaleSettings.SerialPorts;
            //сохраняем конфигурацию каждого com порта для табло
            var portsBoard = _boardSettings.SerialPorts;

            foreach (var port in portsBoard)
            {
                _logger.LogInformation(
                    "Порт: Id={Id}, PortName={PortName}, BaudRate={BaudRate}",
                    port.Id,
                    port.PortName,
                    port.BaudRate);
            }
            //лист, где будут храниться ссылки на фоновые операции
            var tasks = new List<Task>();
            //перебираем ports с конфигурациями com портов 
            foreach (var port in ports)
            {
                //создаем для каждого обьекта свой logger
                var readerLogger = _loggerFactory.CreateLogger<ComPortService>();

                var _comPortService = new ComPortService(port,
                    readerLogger,
                    _storage);

                //создание нового компонента в List
                tasks.Add(
                    _comPortService.ConnectSerialPort(stoppingToken));
            }

            // перебираем ports с конфигурациями com портов для табла
            foreach (var _portsBoard in portsBoard)
            {
                //создаем для каждого обьекта свой logger
                var readerLogger = _loggerFactory.CreateLogger<BoardService>();

                var _boardService = new BoardService(_portsBoard,
                    readerLogger,
                    _storage);

                //создание нового компонента в List
                tasks.Add(
                    _boardService.ConnectSerialPortBoard(stoppingToken, _portsBoard.Id));
            }

            //отдельный логер для класса TcpServerService
            var readerLoggerTcpServerService = _loggerFactory.CreateLogger<TcpServerService>();
            TcpServerService tcpFirstScale = new TcpServerService(readerLoggerTcpServerService, _storage);
            TcpServerService tcpSecondScale = new TcpServerService(readerLoggerTcpServerService, _storage);
            //добавляем работу TCP/IP сервера в колекцию задач
            tasks.Add(tcpFirstScale.StartAsync(stoppingToken, 5002, 1));
            tasks.Add(tcpSecondScale.StartAsync(stoppingToken, 5003, 2));
            //отдельный логер для класса FileService
            var readerLoggerFileService = _loggerFactory.CreateLogger<FileService>();
            FileService _fileService = new FileService(readerLoggerFileService, _storage);
            //добавляем работу изменения файла 1С сервера в колекцию задач
            tasks.Add(_fileService.LoadAsync(stoppingToken));

            //запускаем все задачи
            await Task.WhenAll(tasks);
            //while (!stoppingToken.IsCancellationRequested)
            //{
            //    if (logger.IsEnabled(LogLevel.Information))
            //    {
            //        logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            //    }
            //    await Task.Delay(1000, stoppingToken);
            //}
        }
    }
}
