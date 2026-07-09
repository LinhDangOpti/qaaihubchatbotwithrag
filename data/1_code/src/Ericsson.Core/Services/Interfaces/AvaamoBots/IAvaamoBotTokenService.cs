namespace Ericsson.Core.Services.Interfaces.AvaamoBots
{
    public interface IAvaamoBotTokenService
    {
        string GetUserInfoJwt(ChatBotUserData userData);
    }
}
