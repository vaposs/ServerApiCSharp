using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace server
{
    class MainClass
    {

        public static void Main(string[] args)
        {
            ServerResponse serverResponse = new ServerResponse();

            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            Debug.Write("Старт сервера");
            app.MapGet("/invite", serverResponse.Invite);

            app.Run("http://0.0.0.0:5050");
        }
    }

    class ServerResponse
    {
        public string Invite()
        {
            return ("Invite");
        }
    }

}
