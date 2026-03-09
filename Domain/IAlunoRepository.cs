namespace api_hexagonal.Domain
{
    public interface IAlunoRepository
    {
        public void Create(Aluno aluno);
        public Aluno GetAlunoByFirstName(string alunoFirstName);
        public List<Aluno> GetList();
        public Aluno FindById(Guid id);
        public void Delete(Aluno aluno);
        public Aluno Update(Aluno aluno);
        public Aluno FindByEmail(string email);
    }
}
