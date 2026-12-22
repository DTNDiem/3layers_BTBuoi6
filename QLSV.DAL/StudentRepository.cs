
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL
{
    public class StudentRepository
    {
        public async Task<List<Student>> LayDanhSachAsync()
        {
            using (var db = new QLSVDbContext())
            {
                return await db.Students.ToListAsync();
            }
        }

        public async Task ThemAsync(Student student)
        {
            using (var db = new QLSVDbContext())
            {
                db.Students.Add(student);
                await db.SaveChangesAsync();
            }
        }

        public async Task SuaAsync(Student student)
        {
            using (var db = new QLSVDbContext())
            {
                db.Students.Update(student);
                await db.SaveChangesAsync();
            }
        }

        public async Task XoaAsync(int id)
        {
            using (var db = new QLSVDbContext())
            {
                var student = await db.Students.FindAsync(id);

                if (student == null)
                    throw new Exception("Không tìm thấy sinh viên!");

                db.Students.Remove(student);
                await db.SaveChangesAsync();
            }
        }
    }
}
