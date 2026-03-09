using api_hexagonal.Domain;
using api_hexagonal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace api_hexagonal.Infrastructure.Repositories
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly Context _database;

        public AlunoRepository(Context db)
        {
            this._database = db;
        }

        public void Create(Aluno aluno)
        {
            try
            {
                this._database.Alunos.Add(aluno);
                this._database.SaveChanges();
            }
            catch (Exception ex)
            {
               throw new Exception(ex.Message);
            }    
        }

        public Aluno GetAlunoByFirstName(string alunoFirstName)
        {
            Aluno aluno = _database.Alunos
                .Select(usr => usr)
                .Where(usr => usr.FirstName == alunoFirstName)
                .FirstOrDefault();

            return aluno;
        }

        public List<Aluno> GetList()
        {
            return _database.Alunos.ToList();
        }

        public Aluno FindById(Guid id)
        {
            return _database.Alunos
            .FirstOrDefault(aluno => aluno.Id == id);
        }

        public void Delete(Aluno aluno)
        {
            _database.Alunos.Remove(aluno);
            _database.SaveChanges();

        }

        public Aluno Update(Aluno aluno)
        {
            _database.Alunos.Update(aluno);
            _database.SaveChanges();
            return aluno;

        }

        public Aluno FindByEmail(string email)
        {
            return _database.Alunos
            .FirstOrDefault(aluno => aluno.Email == email);
        }
    }
}
