using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace PromVesServer.Service
{
    public class TcpServerService
    {
        private readonly ILogger<TcpServerService> _logger;
        private readonly CounterStorageService _storage;
        private TcpListener? _listener;
        //private int Port = 5002;
        public TcpServerService(ILogger<TcpServerService> logger, CounterStorageService storage)
        { 
            _logger = logger;
            _storage = storage;
        }
        //метод запуская TCP сервера
        public async Task StartAsync(CancellationToken cancellationToken, int Port, int BourdNumber)
        {
            // Получаем локальный IP
            IPAddress ipAddress = GetLocalIPAddress();
            _listener = new TcpListener(ipAddress, Port);
            //запуск сервера
            _listener.Start();

            _logger.LogInformation("TCP сервер запущен: {ip}:{port}", ipAddress, Port);

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    //ожидание подключения и запуск метода по отправки данных
                    TcpClient client = await _listener.AcceptTcpClientAsync(cancellationToken);
                    _logger.LogInformation(
                    "Принят новый клиент: {Remote}",
                    client.Client.RemoteEndPoint);
                    await HandleClientAsync(client, cancellationToken, BourdNumber);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка TCP сервера");
                }
            }

            _listener.Stop();

            _logger.LogInformation("TCP сервер остановлен");
        }
        //метод отправки данных клиенту
        private async Task HandleClientAsync(TcpClient client, CancellationToken cancellationToken, int BourdNumber)
        {
            try
            {
                IPEndPoint? remote = client.Client.RemoteEndPoint as IPEndPoint;
                NetworkStream stream = client.GetStream();
                while (!cancellationToken.IsCancellationRequested)
                {


                    
                    //var DateTime.UtcNow - LastUpdate

                    //получение данных веса 
                    byte[] buffer = Encoding.UTF8.GetBytes(_storage.GetMessage(BourdNumber));

                    await stream.WriteAsync(buffer, cancellationToken);
                    _logger.LogInformation(
                        "Отправлено клиенту {Remote}: {Message}",
                       remote,
                       buffer);
                    //_logger.LogInformation("Сообщение отправлено");

                    await Task.Delay(100, cancellationToken);
                }
                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка отправки");
            }
            finally
            {
               client.Close();
            }
        }
        //получение локального IP
        private static IPAddress GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());

            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                    return ip;
            }

            throw new Exception("Локальный IPv4 адрес не найден.");
        }
    }
}
