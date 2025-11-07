using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EnvioRapido.Application.Interfaces
{
    public interface IEnviarEmailService
    {
        System.Threading.Tasks.Task EnviarEmailAsync(string toEmail, string subject, string body, bool isHtml = false);
    }
}