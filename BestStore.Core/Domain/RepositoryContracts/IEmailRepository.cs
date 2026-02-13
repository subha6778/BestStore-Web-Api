using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryContracts
{
    public interface IEmailRepository
    {
        Task SendEmail(string subject, string toEmail, string toName, string message);
    }
}
