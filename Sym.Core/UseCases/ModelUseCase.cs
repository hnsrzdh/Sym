using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.UseCases
{
    public class School
    {
        public string Name {  get; set; }
        public string Description { get; set; }
        public List<Classroom> Classrooms { get; set; }
        
    }

    public class Classroom
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Teacher Teacher { get; set; }
        public List<Student> Students { get; set; }

    }
    public class Teacher
    {
        public string Name { get; set; }
        public string LName { get; set; }
        public string Age { get; set; }

    }
    public abstract class Student
    {
        public string Name { get; set; }
        public string LName { get; set; }

    }
    public class Grad1Student : Student
    {
        public string Team {  get; set; }
    }
    public class Grad2Student : Student
    {
        public string Team { get; set; }

    }
    public class Grad3Student : Student {
        public string Team { get; set; }
    }




    public class ModelUseCase:IModelUseCase
    {
        private readonly IModelRepository _modelRepository;

        public ModelUseCase(IModelRepository modelRepository)
        {
            _modelRepository = modelRepository;
        }

        public async Task<Model> GetModelByNameAsync(string name)
        {
            return await _modelRepository.GetModelByIdAsync(name);
        }

        public async Task AddModelAsync(Model model)
        {
            await _modelRepository.AddModelAsync(model);
        }

        public async Task UpdateModelAsync(Model model)
        {
            await _modelRepository.UpdateModelAsync(model);
        }

        public async Task DeleteModelAsync(string name)
        {
            await _modelRepository.DeleteModelAsync(name);
        }
    }
}
