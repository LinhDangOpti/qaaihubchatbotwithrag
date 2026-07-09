using System;
using EPiServer.Data;
using EPiServer.Data.Dynamic;

namespace Ericsson.Core.Models.Apis.Contents;

[EPiServerDataStore(AutomaticallyRemapStore = true, AutomaticallyCreateStore = true)]
public class TokenGenerator
{
    public Identity Id { get; set; }
    public string Token { get; set; }

    public DateTime ExpiredTime { get; set; }
}