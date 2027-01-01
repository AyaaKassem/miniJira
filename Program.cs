
using MiniJira.Core.Projects;
using MiniJira.Core.Users;
using MiniJira.Core.Tasks;

var users = new UserRegistry();
var sara = users.Register("Sara Ali", "sara@team.io");
var omar = users.Register("Omar Adel", "omar@team.io");
var ali = users.Register("Ali mohammed", "ali@team.io");
var heba = users.Register("Heba mostafa", "heba@team.io");
IReadOnlyList<User> registeredUsers = users.Users;

var projects = new ProjectsRegistry(users);
var mob = projects.RegisterProject("Mobile App", "mob", sara.Id);

foreach(User u in registeredUsers)
{
    try
    {
        projects.AddProjectMember(mob.ProjectId, sara.Id, u.Id);
    }
    catch(Exception ex)
    {
        Console.WriteLine($"Failed to Add User: {ex}");
    }
}


try
{
    projects.AddProjectTask(mob.ProjectId, ali.Id, "    Landing page    ");
    projects.AddProjectTask(mob.ProjectId, heba.Id, "Dashboard", TaskPriority.High);
    projects.AddProjectTask(mob.ProjectId, ali.Id, "Setting Page", TaskPriority.Low, 
        DateOnly.FromDateTime(new DateTime(2027, 4, 15)));

    IReadOnlyList<Project> allProjects = projects.Projects;
    Project p = allProjects[0];
    IReadOnlyList<ProjectTask> tasks = p.Tasks;


    projects.AddTaskAssignee(heba.Id, p.ProjectId, tasks[0].Id, heba.Id);
    Console.WriteLine("---------------------------------------");
    projects.DisplayProjects();

    projects.RemoveAssignee(sara.Id,p.ProjectId, tasks[0].Id);

    Console.WriteLine("---------------------------------------");
    projects.DisplayProjects();
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

Console.ReadKey();