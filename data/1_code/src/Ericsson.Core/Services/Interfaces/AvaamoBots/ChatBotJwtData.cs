namespace Ericsson.Core.Services.Interfaces.AvaamoBots
{
    public class ChatBotJwtData
    {
        public string Uuid { get; }
        public string UserFirstName { get; }
        public string UserLastName { get; }
        public string UserFullName { get; }
        public string UserEmail { get; }
        public string UserSignum { get; }
        public string UserAccountId { get; }
        public string UserAccountName { get; }
        public string Productmanuals { get; }
        public string Token { get; }
        public string LastName => this.UserLastName;

        public ChatBotJwtData(ChatBotUserData data)
        {
            Uuid = data.Signum;
            UserFirstName = data.FirstName;
            UserLastName = data.LastName;
            UserFullName = data.FullName;
            UserEmail = data.Email;
            UserSignum = data.Signum;
            UserAccountId = data.AccountId;
            UserAccountName = data.AccountName;
            Productmanuals = data.ProductManuals;
            Token = data.Token;
        }
    }
}
