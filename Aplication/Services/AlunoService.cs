using api_hexagonal.Domain;
using api_hexagonal.DTO;
using api_hexagonal.Interfaces.IServices;

namespace api_hexagonal.Aplication.Services;

public class AlunoService : IAlunoService
{
    private readonly IAlunoRepository _repository;

    public AlunoService(IAlunoRepository repository)
    {
        this._repository = repository;
    }

    // Método responsável por matricular um aluno. Regras de validação devem ser implementadas manualmente aqui.
    public void Matricular(CreateAlunoDTO createAlunoDTO)
    {
        if (createAlunoDTO == null)
            throw new Exception("A informação passada está invalida");

        if (string.IsNullOrWhiteSpace(createAlunoDTO.FirstName))
            throw new ArgumentException("O nome do aluno é obrigatório");

        if (createAlunoDTO.FirstName.Length > 50)
            throw new ArgumentException("O nome do aluno deve conter no máximo 50 caracteres");

        if (!createAlunoDTO.Email.EndsWith("@faculdade.edu"))
            throw new ArgumentException("O email deve conter o domínio @faculdade.edu");

        Aluno alunoOld = this._repository.FindByEmail(createAlunoDTO.Email);
        if (alunoOld != null)
            throw new InvalidOperationException("O email já foi cadastrado");

        Aluno novoAluno = new Aluno
        {
            Email = createAlunoDTO.Email,
            FirstName = createAlunoDTO.FirstName,
            Password = null
        };

        _repository.Create(novoAluno);
    }

    public Aluno GetAlunoByFirstName(string alunoFirstName)
    {
        return _repository.GetAlunoByFirstName(alunoFirstName);
    }

    public List<Aluno> GetList()
    {
        return _repository.GetList();
    }

    public Aluno GetAlunoById(Guid id)
    {
        return _repository.FindById(id);
    }

    public Aluno FindByEmail(string email)
    {
        return _repository.FindByEmail(email);
    }
}
