using PromVesServer.Models;
using PromVesServer.Service;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Text;

namespace PromVesServerCovdor.Service
{
    public class BoardService
    {
        private readonly string NamePort;
        private readonly SerialPort _serialPort;
        private readonly ILogger<BoardService> _logger;
        private readonly CounterStorageService _storage;

        public BoardService(SerialPortSettingsModel settings, ILogger<BoardService> logger, CounterStorageService storage)
        {
            //Индификатор порта
            //IdPort = settings.Id;
            //Название порта
            NamePort = settings.PortName;
            //настройка порта
            _serialPort = new SerialPort
            {
                PortName = settings.PortName,
                BaudRate = settings.BaudRate,
                DataBits = settings.DataBits,
                Parity = settings.Parity,
                StopBits = settings.StopBits,
                Handshake = settings.Handshake
            };
            _logger = logger;
            _storage = storage;
        }

        public async Task ConnectSerialPort(CancellationToken cancellationToken)
        {
            //бесконечный цикл, если будет ошибка возникает - переподключаемся к com порту
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    //открываем com порт
                    _serialPort.Open();

                    _logger.LogInformation("Подключили {Port}", NamePort);


                    while (!cancellationToken.IsCancellationRequested)
                    {
                        _serialPort.Write('\u0002' + "    " + 5555 + '\u000D' + '\u000A');
                        await Task.Delay(500, cancellationToken);
                    }

                    
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("{NamePort} остановлен", NamePort);
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine("{NamePort} уже используется:", NamePort);
                    _logger.LogInformation("порт используется");
                }
                catch (IOException)
                {
                    Console.WriteLine("Порт не найден: " + NamePort);
                    _logger.LogInformation("порт не найден");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка COM-порта: " + NamePort);
                }
                finally
                {
                    if (_serialPort.IsOpen)
                        _serialPort.Close();
                }
            }
        }
    }
}
