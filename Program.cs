
using MiniJira.Core.Projects;
using MiniJira.Core.Users;

var registry = new UserRegistry();
registry.Register("Aya kassem", "aya@gmail.com");
registry.Register("omar Hassan", "omar@team.io");

var allUsers = registry.Users;

User firstUser = allUsers[0];
User secondUser = allUsers[1];

ProjectsRegistry projectRegistry = new ProjectsRegistry(registry);
projectRegistry.RegisterProject("Communicate", "", firstUser.Id);
projectRegistry.RegisterProject("Feezeta", "   fez", secondUser.Id);
//projectRegistry.RegisterProject("ldjf,kd,k", "  fez  ", secondUser.Id);

projectRegistry.DisplayProjects();



