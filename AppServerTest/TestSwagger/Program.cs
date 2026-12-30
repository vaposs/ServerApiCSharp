using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace server
{
    public class MainClass
    {
        public static void Main(string[] args)
        {
            
            // ServerResponse serverResponse = new ServerResponse(); //Закоментировано в Глава 6 - теперь будем автоматически регистрировать зависимость в DI

            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // SWAGGER -------------------------------------------------------------------------------------------------------
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            //---------------------------------------------------------------------------------------------------------------- 

            // Подключения БД -------------------------------------------------------------------------------------------------------
            builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
            //---------------------------------------------------------------------------------------------------------------- 

            // Регистрация ServerResponse в DI ------------------------------------------------------------------------------------------
            builder.Services.AddScoped<ServerResponse>();
            //---------------------------------------------------------------------------------------------------------------- 

            WebApplication app = builder.Build();
            
            // SWAGGER -------------------------------------------------------------------------------------------------------
            app.UseSwagger();
            app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "TEST SWAGGER"); });
            Atentions("Swagger подключен.", ConsoleColor.Green);
            //---------------------------------------------------------------------------------------------------------------- 
            
            // Подключения БД -------------------------------------------------------------------------------------------------------
            ConnectedDataBase(app);
            //  -------------------------------------------------------------------------------------------------------
            
            // брать файлы с папки wwwrot
            app.UseDefaultFiles();
            app.UseStaticFiles();
            
            // ENDPOINTS -------------------------------------------------------------------------------------------------------
            //app.MapGet("/invite", serverResponse.Invite);
            //app.MapGet("/summ", serverResponse.Summ);
            //app.MapPost("/addUser", serverResponse.AddUser);
            //app.MapGet("/showAllUsers", serverResponse.ShowU);
            //app.MapGet("/showAllPlayers", serverResponse.ShowP);
            //---------------------------------------------------------------------------------------------------------------- 
            
            // Глава 5: добавление новых точек - порядок такой же как и в README
            //app.MapGet("/users", serverResponse.GetUsers);
            //app.MapGet("/users/{uui:int}", serverResponse.GetUserByUUI); // поменяли после подключения базы данных
            //app.MapPut("/users/{uui:int}", serverResponse.ReplaceUser); // поменяли после подключения базы данных
            //app.MapPatch("/users/{uui:int}", serverResponse.PatchUser); // поменяли после подключения базы данных
            //app.MapDelete("/users/{uui:int}", serverResponse.DeleteUser); // поменяли после подключения базы данных

            // Глава 6: Обновленные точек с использование лямбда-выражений для работы с БД
            app.MapGet("/users", (ServerResponse sr) => sr.GetUsers());
            app.MapGet("/users/{id:int}", (ServerResponse sr, int id) => sr.GetUserById(id));
            app.MapPost("/users", (ServerResponse sr, User user) => sr.AddUser(user.Name, user.UUI));
            app.MapPut("/users/{id:int}", (ServerResponse sr, int id, User user) => sr.ReplaceUser(id, user.Name, user.UUI));
            app.MapPatch("/users/{id:int}", (ServerResponse sr, int id, User user) => sr.PatchUser(id, user.Name, user.UUI));
            app.MapDelete("/users/{id:int}", (ServerResponse sr, int id) => sr.DeleteUser(id));

            /*
            app.MapGet("/lambda", () => "ламбда выражения");

            app.MapGet("/localFunction", LocalFunction);

            app.MapGet("/globalStaticFunction", StaticServerResponse.Invite);
            */

            string? port = Environment.GetEnvironmentVariable("PORT") ?? "8080";

            app.Run($"http://0.0.0.0:{port}");
        }

        private static void ConnectedDataBase(WebApplication app)
        {
            using(IServiceScope scope = app.Services.CreateScope())
            {
                AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                bool canConnect = db.Database.CanConnect();

                if(canConnect == true)
                {
                    db.Database.Migrate();
                    Atentions($"Подключение к БД: {canConnect}.", ConsoleColor.Green);
                }
                else
                {
                    Atentions($"Подключение к БД: {canConnect}.", ConsoleColor.Red);
                    //Environment.Exit(1);
                }
            }
        }

        private static void Atentions(string line, ConsoleColor color = ConsoleColor.Red)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(line);
            Console.ResetColor();
        }

        /*
        public static string LocalFunction()
        {
            return ("Local Function");
        }
        */
    }

    public class ServerResponse
    {
        //private List<User> _users = new List<User>(); // временое хранилище больше не нужно

        private AppDbContext _db; 

        public ServerResponse(AppDbContext db)
        {
            _db = db;
        }

        private List<Player> _players = new List<Player>();

        // Меняем методы которые работали с List на методы которые будут работать с AppDbContext (БД)
        /*
        public void AddUser(string name, string uui)
        {
            _users.Add(new User(name, uui));
        }

        public List<User> AddUser()
        {
            return _users;
        }
        */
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
    /*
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

        public string ReplaceUser(string name,int uui)
        {
            User tempUser = _users.FirstOrDefault(user => user.UUI == uui);

            if(tempUser is null)
            {
                return $"Пользователя с имя= {name} и uui= {uui} несуществует!";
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
    */
        // Глава 6: Меняем методы которые работали с List на методы которые будут работать с AppDbContext (БД)
        
        public List<User> GetUsers()
        {
            return _db.Users.ToList();
        }

        public User? GetUserById(int id)
        {
            return _db.Users.Find(id);
        }

        public string AddUser(string name, int uui)
        {
            if(_db.Users.Any(user => (user.Name == name && user.UUI == uui)))
            {
                return $"Пользователь с таким name={name} и uui={uui} уже существует.";
            }

            _db.Users.Add(new User(name, uui));
            _db.SaveChanges();
            return $"Пользователь с таким name={name} и uui={uui} добавлен";
        }

        public string ReplaceUser(int id, string name,int uui)
        {
            User? tempUser = _db.Users.Find(id);

            if(tempUser is null)
            {
                return $"Пользователя с таким id={id} не существует";
            }

            if(string.IsNullOrWhiteSpace(name))
            {
                return $"Пустой аргумент name=\"{name}\"";
            }

            tempUser.Raplace(name, uui);
            _db.SaveChanges();
            return $"Данные пользователя c id={id} обновленны на name={name}, uui={uui}";
        }

        public string PatchUser(int id, string? name, int? uui)
        {
            User? tempUser = _db.Users.Find(id);

            if(tempUser is null)
            {
                return $"Пользователя с таким id={id} не существует";
            }

            tempUser.Patch(name, uui);
            _db.SaveChanges();
            return $"Данные пользователя c id={id} обновленны на name={name}, uui={uui}";
        }

        public string DeleteUser(int id)
        {
            User? tempUser = _db.Users.Find(id);

            if(tempUser is null)
            {
                return $"Пользователя с таким id={id} не существует";
            }

            _db.Users.Remove(tempUser);
            _db.SaveChanges();
            return $"Пользователя с id={id} удален";
        }

    }

    public class User
    {
        [Key] // уникальный ключь который сформирует таблица
        public int Id { get; set; } 

        public string Name { get; set; } = "";
        public int UUI { get; set; } 

        public User()
        {
            
        }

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

            if(uui.HasValue)
            {
                UUI = uui.Value;
            }
        }
    }

    public class Player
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

    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<User> Users => Set<User>();
        /*
        // равнозначно 
        // !!! public DbSet<User> Users => Set<User>(); !!!
            или
        public DbSet<User> users
        {
            get { return Set<User>(); } 
        }
        //или
        public DbSet<User> users {get; set;} = null;
        */

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                        .HasIndex(user => user.Id)
                        .IsUnique();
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