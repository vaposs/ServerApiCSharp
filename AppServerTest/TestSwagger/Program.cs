using Microsoft.OpenApi;

namespace server
{
    class MainClass
    {
        public static void Main(string[] args)
        {
            ServerResponse serverResponse = new ServerResponse();

            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            
//            builder.Services.AddEndpointsApiExplorer();
//            builder.Services.AddSwaggerGen();




            WebApplication app = builder.Build();

//            app.UseSwagger();
//            app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Server API v1"); });



            app.MapGet("/invite", serverResponse.Invite);

            app.MapGet("/summ", serverResponse.Summ);

            app.MapPost("/addUser", serverResponse.AddUser);

            app.MapGet("/showAllUsers", serverResponse.Show);

            /*
            app.MapGet("/lambda", () => "ламбда выражения");

            app.MapGet("/localFunction", LocalFunction);

            app.MapGet("/globalStaticFunction", StaticServerResponse.Invite);
            */
            app.Run("http://0.0.0.0:5050");
        }
        /*
        public static string LocalFunction()
        {
            return ("Local Function");
        }
        */
    }

    class ServerResponse
    {
        private List<User> _users = new List<User>();

        public void AddUser(string name, string uui)
        {
            _users.Add(new User(name, uui));
        }

        public List<User> Show()
        {
            return _users;
        }

        public string Invite()
        {
            return ("Invite");
        }

        public string Summ(int a, int b, char operation)
        {
            switch (operation)
            {
                case '+':
                    return (a+b).ToString();
                case '*':
                    return (a*b).ToString();
                case '-':
                    return (a-b).ToString();
                case '/':
                    if(b != 0)
                    {
                        return ((double)a/b).ToString();
                    }
                    else
                    {
                        return 0.ToString();
                    }
                default:
                    return 0.ToString();
            }
        }
    }

    class User
    {
        public string Name {get; private set; }
        public int UUI {get; private set; }

        public User(string name, string uui)
        {
            Name = name;

            if(int.TryParse(uui, out int _uui))
            {
                UUI = _uui;
            }
            else
            {
                UUI = 0;
            }
        }
    }
    
    /*
    class StaticServerResponse
    {
        public static string Invite()
        {
            return ("Invite");
        }
    }
    */
}
