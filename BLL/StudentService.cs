
using DAL;
using DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BLL
{
    public class StudentService
    {
        private readonly StudentRepository _repository;

        public StudentService(StudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Student>> LayDanhSachAsync()
        {
            return await _repository.LayDanhSachAsync();
        }

        public async Task ThemAsync(Student student)
        {
            await _repository.ThemAsync(student);
        }

        public async Task SuaAsync(Student student)
        {
            await _repository.SuaAsync(student);
        }

        public async Task XoaAsync(int id)
        {
            await _repository.XoaAsync(id);
        }
    }
}
