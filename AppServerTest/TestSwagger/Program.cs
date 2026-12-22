using Microsoft.OpenApi;

namespace server
{
    class MainClass
    {
        public static void Main(string[] args)
        {
            ServerResponse serverResponse = new ServerResponse();

            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            
            // SWAGGER -------------------------------------------------------------------------------------------------------
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            //---------------------------------------------------------------------------------------------------------------- 

            WebApplication app = builder.Build();
            
            // SWAGGER -------------------------------------------------------------------------------------------------------
            app.UseSwagger();
            app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "TEST SWAGGER"); });
            //---------------------------------------------------------------------------------------------------------------- 
            
            
            // ENDPOINTS -------------------------------------------------------------------------------------------------------
            app.MapGet("/invite", serverResponse.Invite);

            app.MapGet("/summ", serverResponse.Summ);

            app.MapPost("/addUser", serverResponse.AddUser);

            app.MapGet("/showAllUsers", serverResponse.ShowU);

            app.MapGet("/showAllPlayers", serverResponse.ShowP);
            //---------------------------------------------------------------------------------------------------------------- 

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
        private List<Player> _players = new List<Player>();

        public void AddUser(string name, string uui)
        {
            _users.Add(new User(name, uui));
        }

        public List<User> ShowU()
        {
            return _users;
        }

        public List<Player> ShowP()
        {
            return _players;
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
                    return (a + b).ToString();
                case '*':
                    return (a * b).ToString();
                case '-':
                    return (a - b).ToString();
                case '/':
                    if (b != 0)
                    {
                        return ((double)a / b).ToString();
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
        public string Name { get; private set; }
        public int UUI { get; private set; }

        public User(string name, string uui)
        {
            Name = name;

            if (int.TryParse(uui, out int _uui))
            {
                UUI = _uui;
            }
            else
            {
                UUI = 0;
            }
        }
    }

    class Player
    {
        public int Id {get; private set; }
        public string Name {get; private set;}
        public bool Status {get; private set;}

        public Player(int id, string name, bool status)
        {
            Id = id;
            Name = name;
            Status = status;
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



/*

            // ТЕСТИРОВАНИЕ HTML

            // ТЕСТИРОВАНИЕ HTML -16
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });
            // --------
            app.UseCors();
            // --------



*/