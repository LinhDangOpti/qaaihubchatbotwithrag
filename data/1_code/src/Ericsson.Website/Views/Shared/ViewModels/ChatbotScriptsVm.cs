using System;

namespace Ericsson.Website.Views.Shared.ViewModels
{
    public class ChatbotScriptsVm
    {
        public bool EnableChatbot { get; set; }
        public Uri ChatBotUrl { get; set; }

        public bool EnableChatBotForAnonymousUser { get; set; }
        public Uri ChatBotForAnonymousUserUrl { get; set; }
    }
}
