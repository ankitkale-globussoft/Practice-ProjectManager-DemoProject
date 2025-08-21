using Practice_ProjectManager.Data;
using Practice_ProjectManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_ProjectManager.Services
{
    public class ProjectService
    {
        private readonly AppDbContext _context;

        public ProjectService(AppDbContext context)
        {
            _context = context;
        }

        public List<Project> GetAllProjects()
        {
            return _context.Projects.ToList();
        }

        public void AddProject(string projectName)
        {
            if (!_context.Projects.Any(p => p.Name.ToLower() == projectName.ToLower()))
            {
                var project = new Project { Name = projectName };
                _context.Projects.Add(project);
                _context.SaveChanges();
            }
        }

        public Project GetProjectById(int id)
        {
            return _context.Projects.FirstOrDefault(p => p.Id == id);
        }
    }
}
