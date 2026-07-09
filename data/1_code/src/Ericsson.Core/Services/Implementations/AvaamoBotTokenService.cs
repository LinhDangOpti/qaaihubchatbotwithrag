#nullable enable
using Ericsson.Core.Services.Interfaces.AvaamoBots;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Collections.Generic;
using System.Text;

namespace Ericsson.Core.Services.Implementations
{
    /// <summary>
    /// Service for Avaamo Bot Token
    /// </summary>
    public class AvaamoBotTokenService : IAvaamoBotTokenService
    {
        private readonly string _secretKey;

        public AvaamoBotTokenService(string userInfoSecretKey)
        {
            _secretKey = userInfoSecretKey;
        }

        public string GetUserInfoJwt(ChatBotUserData userData)
        {
            string serializedUserData = GetUserDataJsonString(userData);
            SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
            {
                TokenType = JwtConstants.TokenType,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey)), SecurityAlgorithms.HmacSha256),
                Claims = JsonConvert.DeserializeObject<Dictionary<string, object>>(serializedUserData),
                AdditionalHeaderClaims = new Dictionary<string, object> { { "cty", JwtConstants.TokenType } }
            };
            JsonWebTokenHandler tokenHandler = new()
            {
                SetDefaultTimesOnTokenCreation = false,
            };
            string securityToken = tokenHandler.CreateToken(tokenDescriptor);
            return securityToken;
        }

        private static string GetUserDataJsonString(ChatBotUserData userData)
        {
            ChatBotJwtData chatBotJwtData = new(userData);
            string serializedUserData = JsonConvert.SerializeObject(chatBotJwtData, new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
            });

            return serializedUserData;
        }
    }
}
