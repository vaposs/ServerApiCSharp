namespace server
{
    class MainClass
    {
        public static void Main(string[] args)
        {
            ServerResponse serverResponse = new ServerResponse();

            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            WebApplication app = builder.Build();

            app.MapGet("/lambda", () => "ламбда выражения");

            app.MapGet("/invite", serverResponse.Invite);

            app.MapGet("/localFunction", LocalFunction);

            app.MapGet("/globalStaticFunction", StaticServerResponse.Invite);

            app.Run("http://0.0.0.0:5050");
        }

        public static string LocalFunction()
        {
            return ("Local Function");
        }
    }

    class ServerResponse
    {
        public string Invite()
        {
            return ("Invite");
        }
    }

    class StaticServerResponse
    {
        public static string Invite()
        {
            return ("Invite");
        }
    }
}
