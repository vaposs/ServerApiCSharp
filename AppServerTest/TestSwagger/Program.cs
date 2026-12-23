using Microsoft.EntityFrameworkCore;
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
            //app.MapGet("/invite", serverResponse.Invite);

            //app.MapGet("/summ", serverResponse.Summ);

            //app.MapPost("/addUser", serverResponse.AddUser);

            //app.MapGet("/showAllUsers", serverResponse.ShowU);

            //app.MapGet("/showAllPlayers", serverResponse.ShowP);
            //---------------------------------------------------------------------------------------------------------------- 
            
            // Глава 5: добавление новых точек - порядок такой же как и в README
            
            app.MapGet("/users", serverResponse.GetUsers);

            app.MapGet("/users/{uui:int}", serverResponse.GetUserByUUI);

            app.MapPost("/users", serverResponse.AddUser);

            app.MapPut("/users/{uui:int}", serverResponse.ReplaceUser);

            app.MapPatch("/users/{uui:int}", serverResponse.PatchUser);

            app.MapDelete("/users/{uui:int}", serverResponse.DeleteUser);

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
    
        // Глава 5: добавление новых методов - порядок такой же как и в README

        public List<User> GetUsers()
        {
            return _users;
        }

        public User? GetUserByUUI(int uui)
        {
            User tempUser = _users.FirstOrDefault(u => u.UUI == uui);

            if(tempUser != null)
            {
                return tempUser;
            }

            return null;
        }

        public void AddNewUser(string name, int uui)
        {
            _users.Add(new User(name, uui));
        } 

        public string ReplaceUser(string name, int uui)
        {
            User tempUser = _users.FirstOrDefault(user => user.UUI == uui);

            if(tempUser is null)
            {
                return $"Пользователя с имя={name} и uui={uui} несуществует!";
            }
            else if(string.IsNullOrWhiteSpace(name))
            {
                return $"Пустой аргумент name=\"{name}\"";
            }

            tempUser.Raplace(name, uui);
            
            return $"Данные пользователя обновленны, name ={name}, uui={uui}";
        }
    
        public string PatchUser(string? name, int? uui )
        {
            User tempUser = _users.FirstOrDefault(u => u.UUI == uui);

            if(tempUser is null)
            {
                return $"Пользователя с имя={name} и uui={uui} несуществует!";
            }
            else if(string.IsNullOrWhiteSpace(name))
            {
                return $"Пустой аргумент name=\"{name}\"";
            }

            tempUser.Patch(name, uui);

            return $"Данные пользователя обновленны, name ={name}, uui={uui}";
        }
    
        public string DeleteUser(int uui)
        {
            int countRemove = _users.RemoveAll(u => u.UUI == uui);

            return countRemove == 0 ? $"Пользователя с uui={uui} несуществует!" : $"Пользователь с uui={uui} удален";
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

        public User(string name, int uui)
        {
            Name = name;
            UUI = uui;
        }

        public void Raplace(string name, int uui)
        {
            Name = name;
            UUI = uui;
        }

        public void Patch(string? name, int? uui)
        {
            if(name != null)
            {
                Name = name;
            }

            if(uui != UUI)
            {
                UUI = uui.Value;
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

    class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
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