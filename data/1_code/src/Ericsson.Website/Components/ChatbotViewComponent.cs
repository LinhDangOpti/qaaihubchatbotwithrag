using System;
using System.Threading.Tasks;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Components;

public class ChatbotViewComponent : ViewComponent
{ 
    private readonly ISettingRepository _settingRepository;

    public ChatbotViewComponent(ISettingRepository settingRepository)
    {
        _settingRepository = settingRepository;
    }

    public Task<IViewComponentResult> InvokeAsync()
    {
        var settingPage = _settingRepository.SiteSettings;

        var enableAuthenticatedChatbot = settingPage.EnableChatbot;
        var enableAnonymousChatbot = settingPage.EnableChatBotForAnonymousUser;

        Uri authenticatedChatbotUri = null;
        if (enableAuthenticatedChatbot)
        {
            Uri.TryCreate(settingPage.ChatBotUrl, UriKind.Absolute, out authenticatedChatbotUri);
        }

        Uri anonymousChatbotUri = null;
        if (enableAnonymousChatbot)
        {
            Uri.TryCreate(settingPage.ChatBotForAnonymousUserUrl, UriKind.Absolute, out anonymousChatbotUri);
        }

        var chatbotVm = new Views.Shared.ViewModels.ChatbotScriptsVm
        {
            EnableChatbot = enableAuthenticatedChatbot,
            ChatBotUrl = authenticatedChatbotUri,
            EnableChatBotForAnonymousUser = enableAnonymousChatbot,
            ChatBotForAnonymousUserUrl = anonymousChatbotUri,
        };
        
        return Task.FromResult<IViewComponentResult>(View(chatbotVm));
    }
}