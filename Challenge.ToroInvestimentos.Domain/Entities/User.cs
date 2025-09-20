using Challenge.ToroInvestimentos.Domain.ValueObjects;
using System.Security.Cryptography;

namespace Challenge.ToroInvestimentos.Domain.Entities
{
    public class User : BaseEntity
    {
        public long UserId { get; private set; }
        public long CustomerId { get; private set; }
        public string Login { get; private set; }
        public Password Password { get; private set; }
        public DateTime PasswordLastUpdateAt { get; private set; }
        public bool Active { get; private set; }

        public bool ValidateUserAccess(string password)
        {
            if(string.IsNullOrEmpty(password)) 
                throw new ArgumentNullException("Senha informada é inválida.");
            if(PasswordLastUpdateAt.AddDays(90) < DateTime.Now)
                throw new Exception("Senha expirou, solicite uma nova senha.");
            if(!Active)
                throw new Exception("O cliete se encontra inativo");
            if(!Password.Equals(password))
                throw new Exception("O cliete se encontra inativo");
        
            return true;
        }
    }
}
