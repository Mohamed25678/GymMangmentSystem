using GymMangmentSystemDemo_02.Temblets;

namespace GymMangmentSystemDemo_02.Service.Contract
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }

}
