using PromVesServer.Models;
using PromVesServer.Service;
using System;
using System.Collections.Generic;
using System.Globalization;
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
        //метод по открытию com порта и отправки данных на табло var dataWeight = _storage.GetWeight(numberBoud);
        public async Task ConnectSerialPortBoard(CancellationToken cancellationToken, int numberBoud)
        {
            //бесконечный цикл, если будет ошибка возникает - переподключаемся к com порту
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    //открываем com порт
                    _serialPort.Open();
                    _logger.LogInformation("Подключили порт табла {Port}", NamePort);
                    //сумма веса
                    decimal SumWeighing;
                    //перменная для получения значений веса/ошибок
                    string dataWeighing;
                    List<string> WeighingCards = new List<string>();
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        //изначалная сумма операции
                        SumWeighing = 0;
                        //получаем значения с весов
                        dataWeighing = _storage.GetWeight(numberBoud);
                        WeighingCards = dataWeighing.Split(';').ToList();
                        //если записей нет или соединения нет, то записываем в статус ошибку
                        if (!dataWeighing.Contains("OFFLINE") && !string.IsNullOrWhiteSpace(dataWeighing))
                        {
                            for (int i = 0; WeighingCards.Count > i; i++)
                            {
                                //парсим
                                if (decimal.TryParse(WeighingCards[i], out var weight))
                                {
                                    //складываем
                                    SumWeighing += weight;
                                }
                                else
                                {
                                    _logger.LogWarning("Не удалось преобразовать значение веса: {Value}", WeighingCards[i]);
                                    break;
                                }
                            }
                            SumWeighing = SumWeighing / 1000m;
                            _logger.LogDebug("значение: " + SumWeighing);
                            _serialPort.Write('\u0002' + "     " + SumWeighing.ToString("F2", CultureInfo.InvariantCulture).Replace(',', '.') + '\u000D' + '\u000A');
                            _logger.LogDebug($"Вес {SumWeighing:F2} передан.");

                            // Пауза 100 мс
                            await Task.Delay(500, cancellationToken);
                        }
                        else
                        {
                            // Пауза 100 мс
                            await Task.Delay(100, cancellationToken);
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("{NamePort} остановлен", NamePort);
                    //await Task.Delay(100, cancellationToken);
                }
                catch (UnauthorizedAccessException)
                {
                    // Console.WriteLine("{NamePort} уже используется:", NamePort);
                    _logger.LogInformation("порт используется");
                    //await Task.Delay(1000, cancellationToken);
                }
                catch (IOException)
                {
                    // Console.WriteLine("Порт не найден: " + NamePort);
                    _logger.LogInformation("порт не найден");
                    // await Task.Delay(1000, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка COM-порта: " + NamePort);
                    //await Task.Delay(100, cancellationToken);
                }
                finally
                {
                    try
                    {
                        // После ошибки закрываем порт перед повторным подключением.
                        if (_serialPort.IsOpen)
                            _serialPort.Close();

                        // Ждём перед повторной попыткой подключения.
                        // Ожидание пропускается, если сервис уже остановлен.
                        if (!cancellationToken.IsCancellationRequested)
                        {
                            await Task.Delay(3000, cancellationToken);
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        // Отмена задержки является штатным завершением работы,
                        // а не ошибкой COM-порта.
                        _logger.LogDebug("Ожидание повторного подключения отменено для порта {Port}", NamePort);
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        _logger.LogError(ex, "Нет доступа при закрытии порта {Port}", NamePort);
                    }
                    catch (IOException ex)
                    {
                        _logger.LogError(ex, "Ошибка ввода-вывода при закрытии порта {Port}", NamePort);
                    }
                    catch (InvalidOperationException ex)
                    {
                        _logger.LogError(ex, "Некорректное состояние порта {Port} при завершении цикла", NamePort);
                    }
                    catch (Exception ex)
                    {
                        // Защищаем метод от выхода исключения из finally,
                        // чтобы ошибка очистки не остановила весь сервис.
                        _logger.LogError(ex, "Ошибка завершения работы с портом {Port}", NamePort);
                    }
                }
            }
        }
    }
}
