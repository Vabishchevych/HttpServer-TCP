using System;
using System.Net;
using System.Net.Mime;
using System.Net.Sockets;
using System.Text;

namespace HttpServer;

class HttpServer
{

    static int num = 0;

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
                string contentType = "";
                string location = "";

                byte[] bodyBytes = [];

                if(method == "GET" && path == "/")
                {
                    statusLine = "HTTP/1.1 200 OK";
                    contentType = "Content-Type: text/html; charset=utf-8";
                    bodyBytes = await File.ReadAllBytesAsync("public/index.html");
                } else if(method == "GET" && path == "/f")
                {
                    statusLine = "HTTP/1.1 200 OK";
                    contentType = "Content-Type: text/plain; charset=utf-8";
                    bodyBytes = Encoding.UTF8.GetBytes("FFFFFFFFFFFFFFFFFFFFFFF");
                } else if(method == "GET" && (path == "/favicon.ico" || path == "/img/logo.png"))
                {
                    statusLine = "HTTP/1.1 200 OK";
                    contentType = "Content-Type: image/png";
                    bodyBytes = await File.ReadAllBytesAsync("public/img/logo.png");
                } else if(method == "GET" && path == "/style.css")
                {
                    statusLine = "HTTP/1.1 200 OK";
                    contentType = "Content-Type: text/css";
                    bodyBytes = await File.ReadAllBytesAsync("public/style.css");
                }
                else if(method == "POST" && path == "/number")
                {
                    num++;
                    statusLine = "HTTP/1.1 303 See Other";
                    location = "Location: /number";
                } else if(method == "GET" && path == "/number")
                {
                    statusLine = "HTTP/1.1 200 OK";
                    contentType = "Content-Type: text/plain; charset=utf-8";
                    bodyBytes = Encoding.UTF8.GetBytes($"{num}");
                }
                else
                {
                    statusLine = "HTTP/1.1 404 Not Found";
                    contentType = "Content-Type: text/plain; charset=utf-8";
                    bodyBytes = Encoding.UTF8.GetBytes("404 Not Found");
                }
                
                string headers = $"{statusLine}\r\n" + 
                                (contentType != "" ? $"{contentType}\r\n" : "") + 
                                (location != "" ? $"{location}\r\n" : "") +
                                $"Content-Length: {bodyBytes.Length}\r\n" + "\r\n";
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