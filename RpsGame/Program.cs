using System.Security.Cryptography;
using RpsGame.Game;

const string DefaultPort = "5077";
const string MoveRequired = "Choose a move.";
const string MoveOutOfRange = "The chosen move does not exist.";
const string RoundNotFound = "This round has expired. Start a new one.";

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<RoundStore>();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/rounds", (StartRequest request, RoundStore store) =>
{
    string? error = MovesValidator.Validate(request.Moves);
    if (error is not null){
        return Results.BadRequest(new { error });
    }

    List<string> moves = request.Moves!.Select(m => m.Trim()).ToList();
    int computer = RandomNumberGenerator.GetInt32(moves.Count);
    string key = Commitment.NewKey();
    string roundId = store.Add(new Round(moves, computer, key));
    return Results.Ok(new { roundId, hmac = Commitment.Sign(key, moves[computer]) });
});

app.MapPost("/api/rounds/{id}/play", (string id, PlayRequest request, RoundStore store) =>
{
    if (request.PlayerMove is not int player){
        return Results.BadRequest(new { error = MoveRequired });
    }

    Round? round = store.Take(id);
    if (round is null){
        return Results.NotFound(new { error = RoundNotFound });
    }
    if (player < 0 || player >= round.Moves.Count) {
        return Results.BadRequest(new { error = MoveOutOfRange });
    }

    string result = Rules.Judge(player, round.ComputerIndex, round.Moves.Count).ToString().ToLowerInvariant();
    return Results.Ok(new { computerMove = round.ComputerIndex, key = round.Key, result });
});

string port = Environment.GetEnvironmentVariable("PORT") ?? DefaultPort;
app.Run($"http://0.0.0.0:{port}");

record StartRequest(List<string>? Moves);
record PlayRequest(int? PlayerMove);
