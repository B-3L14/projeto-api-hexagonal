using api_hexagonal.DTO;
using api_hexagonal.Domain;

namespace api_hexagonal.Interfaces.IServices
{
    public interface IAlunoService
    {
        public void Matricular(CreateAlunoDTO createAlunoDTO);
        public Aluno GetAlunoByFirstName(string alunoFirstName);
        public List<Aluno> GetList();
        public Aluno GetAlunoById(Guid Id);

        public Aluno FindByEmail(string email);
    }
}
