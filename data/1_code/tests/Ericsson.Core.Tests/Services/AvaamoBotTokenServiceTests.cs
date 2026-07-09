using Ericsson.Core.Services.Implementations;
using Ericsson.Core.Services.Interfaces.AvaamoBots;

namespace Ericsson.Core.Tests.Services
{
    public class AvaamoBotTokenServiceTests
    {
        private readonly IAvaamoBotTokenService _tokenService;

        public AvaamoBotTokenServiceTests()
        {
            _tokenService = new AvaamoBotTokenService("4DED4766-8D25-4685-B6BF-92AB4BB48585");
        }

        [Test]
        public void GetJwt_Should_Return_Correct_JwtString()
        {
            ChatBotUserData input = new()
            {
                Signum = "ESAPMAN",
                FirstName = "Saptarshi",
                LastName = "Mandal",
                FullName = "Saptarshi Mandal",
                Email = "saptarshi.mandal@ericsson.com",
                AccountId = "test account id",
                AccountName = "test account name",
                ProductManuals = "test product manuals",
            };
            string expect = "eyJhbGciOiJIUzI1NiIsImN0eSI6IkpXVCIsInR5cCI6IkpXVCJ9.eyJ1dWlkIjoiRVNBUE1BTiIsInVzZXJGaXJzdE5hbWUiOiJTYXB0YXJzaGkiLCJ1c2VyTGFzdE5hbWUiOiJNYW5kYWwiLCJ1c2VyRnVsbE5hbWUiOiJTYXB0YXJzaGkgTWFuZGFsIiwidXNlckVtYWlsIjoic2FwdGFyc2hpLm1hbmRhbEBlcmljc3Nvbi5jb20iLCJ1c2VyU2lnbnVtIjoiRVNBUE1BTiIsInVzZXJBY2NvdW50SWQiOiJ0ZXN0IGFjY291bnQgaWQiLCJ1c2VyQWNjb3VudE5hbWUiOiJ0ZXN0IGFjY291bnQgbmFtZSIsInByb2R1Y3RtYW51YWxzIjoidGVzdCBwcm9kdWN0IG1hbnVhbHMiLCJ0b2tlbiI6bnVsbCwibGFzdE5hbWUiOiJNYW5kYWwifQ.-cRqDk_uq9KBgiT2CLTezvjMTU7JK2cfX3ONHfyiQ1s";
            string actual = _tokenService.GetUserInfoJwt(input);

            Assert.That(actual, Is.EqualTo(expect));
        }
    }
}