using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration
{
    public class ChatbotConfiguration
    {
        private const string _sectionName = "Chatbot";

        public ChatbotConfiguration(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        public string UserInfoJwtSecretKey
        {
            get; set;
        }

    }
}
