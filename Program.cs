
using MiniJira.Core.Users;

Console.WriteLine("Hello, World!");
var people = new (string Name, string Email)[]
{
    ("Sara Ali",    "Sara@Team.io"),
    ("Omar Hassan", "omar@team.io"),
    (" Lina Adel ", " lina@team.io "),
    ("Youssef Nabil", "youssef.n@company.com"),
    ("Mariam Fathy",  "mariam@dev.org"),
    ("Sara Duplicate", " SARA@team.io "),
};

var registry = new UserRegistry();
foreach (var p in people)
{
    try
    {
        registry.Register(p.Name, p.Email);
    }
    catch (ArgumentException ar)
    {
        Console.WriteLine(ar);
    }catch(InvalidOperationException ip)
    {
        Console.WriteLine(ip);
    }catch(Exception ex)
    {
        Console.WriteLine(ex);
    }
}

foreach (User u in registry.Users)
{
    Console.WriteLine($"User Name: {u.Name}, Email: {u.Email}, Id: {u.Id}");
}