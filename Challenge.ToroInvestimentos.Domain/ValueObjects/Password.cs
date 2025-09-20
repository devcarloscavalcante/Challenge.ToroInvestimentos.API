using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge.ToroInvestimentos.Domain.ValueObjects
{
    public sealed class Password : IEquatable<Password>
    {
        private readonly Password _value;

        public Password()
        {
            _value = new Password();    
        }

        public Password(string password)
        {
            if(password == null) throw new ArgumentNullException("The 'Password' should contains values.");

            password = ConvertMd5(password);
            _value = new Password(password);
        }

        public override bool Equals(object? obj)
        {
            if (obj is null)
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj is string @string)
            {
                return new Password(@string) == _value;
            }

            return ((Password)obj)._value == _value;
        }

        public string ConvertMd5(string password)
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                var inputBytes = System.Text.Encoding.ASCII.GetBytes(password);
                var hashBytes = md5.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes);
            }
        }

        public bool Equals(Password? other)
        {
            if (other is null) return false;
            return _value == other._value;
        }
    }
}
