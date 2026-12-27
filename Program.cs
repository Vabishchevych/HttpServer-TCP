using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace HttpServer;

class HttpServer
{
    static async Task Main()
    {
        int port = 8080;
        TcpListener tcpListener = new TcpListener(IPAddress.Loopback, port);
        tcpListener.Start();

        Console.WriteLine("Server run");

        while(true)
        {
            TcpClient client = await tcpListener.AcceptTcpClientAsync();   
            _ = ClientAsync(client);
        }
    }

    static async Task ClientAsync(TcpClient client)
    {
        using (client)
        using (var stream = client.GetStream())
        try
        {
            while(true)
            {

                byte[] buffer = new byte[4096];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if(bytesRead == 0) break;

                string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                Console.WriteLine(request);

                string firstLine = request.Split('\n')[0].TrimEnd('\r');
                string[] parts = firstLine.Split(' ');

                string method = parts.Length > 0 ? parts[0] : "";
                string path = parts.Length > 1 ? parts[1] : "";

                string statusLine = "";
                string body = "";

                if(method == "GET" && path == "/")
                {
                    statusLine = "HTTP/1.1 200 OK";
                    body = "<!DOCTYPE html><html lang=\"uk\"><head><meta charset=\"UTF-8\"><title>Тест</title></head><body><button onclick=\"alert('OK')\">Кнопка</button> <input type=\"text\" placeholder=\"Текст\"> <input type=\"range\" min=\"0\" max=\"100\" value=\"50\"> <input type=\"checkbox\" checked> <input type=\"radio\" name=\"r\" checked> <input type=\"radio\" name=\"r\"> <input type=\"color\" value=\"#0088cc\"> <select><option>Варіант 1</option><option>Варіант 2</option></select> <progress value=\"70\" max=\"100\"></progress></body></html>";
                } else if(method == "GET" && path == "/f")
                {
                    statusLine = "HTTP/1.1 200 OK";
                    body = "FFFFFFFFFFFFFFFFFFFFFFF";
                } else
                {
                    statusLine = "HTTP/1.1 404 Not Found";
                    body = "404 Not Found";
                }

                byte[] bodyBytes = Encoding.UTF8.GetBytes(body);
                string headers = $"{statusLine}\r\n" + "Content-Type: text/html; charset=utf-8\r\n" + $"Content-Length: {bodyBytes.Length}\r\n" + "\r\n";
                byte[] headerBytes = Encoding.UTF8.GetBytes(headers);

                await stream.WriteAsync(headerBytes, 0, headerBytes.Length);
                await stream.WriteAsync(bodyBytes, 0, bodyBytes.Length);
            }       
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);   
        }
    }
}