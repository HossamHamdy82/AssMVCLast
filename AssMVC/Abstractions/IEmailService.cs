using MVC_project.MailHelper;

namespace MVC_project.Abstractions
{
    public interface IEmailService
    {
        Task SendEmail(Email email);
    }
}
