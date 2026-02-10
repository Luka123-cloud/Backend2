using Microsoft.AspNetCore.Mvc;
using names; 

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
// query
app.MapGet("/user", (string name, int? age) => $"Name: {name}, age: {age??0}");
// body
app.MapPost("/where", (User user) =>
{
    return $"Not Found {user.id}: {user.Name}";
});
// query + body
app.MapPost("/mixed", ([FromQuery] string queryParam, [FromBody] MixedRequest data) =>
    $"query = {queryParam}, body = {data.BodyParam}");
// через put
app.MapPut("/put", (string pet) => $"My pet is {pet}!");
// через patch
app.MapPatch("/patch", (UserPatch request) =>
{
    var result = "Привет ";
    if (request.Name != null)
    {
        result += $"{request.Name}";
    }
    else
    {
        result += "Имя не указано";
    }
    return result;
});
app.MapGet("/", () => $"Hello.com");
app.Run();
/* 
1.
 curl.exe "http://localhost:5091/user?name=Sarah&age=25"
2.
curl.exe -X POST "http://localhost:5091/where" `
          -H "Content-Type: application/json" `
          -d "{\""id\"":1389238,\""Name\"":\""Maria\""}"
3. mixed
$body = @{
     BodyParam = "Hello World"
 } | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5091/mixed?queryParam=test123" `
   -Method Post `
   -ContentType "application/json" `
   -Body $body
4.
 curl.exe -X PUT "http://localhost:5091/put?pet=dog"
5.
 curl.exe -X PATCH "http://localhost:5091/patch" `
   -H "Content-Type: application/json" `
   -d "{\""Name\"":\""Анна\""}"
для запуска cd C:\Users\Admin\source\repos\http\http
taskkill /PID 29692 /F
dotnet run
*/
