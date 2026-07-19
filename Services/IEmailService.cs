namespace WaterWastageManagement.Services
{
    public interface IEmailService
    {
        // By assigning "= null", you make this parameter optional
        Task SendWelcomeEmailAsync(string userEmail, string userName, string otpCode = null);
    }
}