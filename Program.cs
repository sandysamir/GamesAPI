using GameStore.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();



List<GameDto> gameDtos = [

    new(1, "The Witcher 3", "RPG", 39.99M, new DateOnly(2015, 5, 19)),
    new(2, "Elden Ring", "Action RPG", 59.99M, new DateOnly(2022, 2, 25)),
    new(3, "Minecraft", "Sandbox", 26.95M, new DateOnly(2011, 11, 18)),
    new(4, "FIFA 23", "Sports", 69.99M, new DateOnly(2022, 9, 30)),
    new(5, "God of War", "Action", 49.99M, new DateOnly(2018, 4, 20)),
    new(6, "Cyberpunk 2077", "RPG", 29.99M, new DateOnly(2020, 12, 10)),
    new(7, "Call of Duty: Modern Warfare II", "Shooter", 69.99M, new DateOnly(2022, 10, 28)),
    new(8, "Animal Crossing: New Horizons", "Simulation", 59.99M, new DateOnly(2020, 3, 20)),
    new(9, "League of Legends", "MOBA", 0.00M, new DateOnly(2009, 10, 27)),  // Free to play
    new(10, "Among Us", "Party", 4.99M, new DateOnly(2018, 6, 15))

    ];
app.MapGet("/", () => "Hello World!");
app.MapGet("games", () =>gameDtos);

app.Run();
