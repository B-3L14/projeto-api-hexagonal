namespace api_hexagonal.Domain
{
    public class Aluno
    {
        public Guid Id { get; set; }
        public String FirstName { get; set; }

        public String Email { get; set; }

        public String? Password { get; set; }
        public DateTime CreatedAt { get; protected set; } = DateTime.Now;
        public DateTime? RemovedAt { get; set; }
        
    }
}
