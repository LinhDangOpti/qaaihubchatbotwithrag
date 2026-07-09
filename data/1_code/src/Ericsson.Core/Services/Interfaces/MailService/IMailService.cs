using System.Threading.Tasks;
using Ericsson.Core.Models;

namespace Ericsson.Core.Services.Interfaces.MailService
{
    public interface IMailService
    {
        /// <summary>
        /// Send email via SMTP
        /// </summary>
        /// <param name="mailRequest">Contains email information such as: body, subject, attachment...</param>
        /// <returns>The boolean result suggests that the function will likely return true upon successful completion of the email sending process, and false if there are any issues or failures during the operation</returns>
        Task<bool> SendAsync(MailRequest mailRequest);
    }
}