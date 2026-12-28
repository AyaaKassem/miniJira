
using MiniJira.Core.Projects;
using MiniJira.Core.Users;

var users = new UserRegistry();
var sara = users.Register("Sara Ali", "sara@team.io");
var omar = users.Register("Omar Adel", "omar@team.io");
var ali = users.Register("Ali mohammed", "ali@team.io");
var heba = users.Register("Heba mostafa", "heba@team.io");

var projects = new ProjectsRegistry(users);
var mob = projects.RegisterProject("Mobile App", "mob", sara.Id);

try
{
    projects.AddProjectMember(mob.ProjectId, sara.Id, omar.Id);
    projects.AddProjectMember(mob.ProjectId, sara.Id, ali.Id);
    projects.AddProjectMember(mob.ProjectId, heba.Id, heba.Id);

    projects.DisplayProjects();
    Console.WriteLine("---------------------------------------");

    //projects.ChangeUserRole(mob.ProjectId, sara.Id, ali.Id, UserRole.Admin);
    //projects.DisplayProjects();
    //Console.WriteLine("---------------------------------------");

    //projects.RemoveProjectMember(mob.ProjectId, sara.Id, sara.Id);
    //projects.DisplayProjects();
    //Console.WriteLine("---------------------------------------");

    //projects.RemoveProjectMember(mob.ProjectId, ali.Id, ali.Id);
    //projects.DisplayProjects();
    //Console.WriteLine("---------------------------------------");
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

Console.ReadKey();