using MimeKit.Cryptography;
using Org.BouncyCastle.Bcpg.OpenPgp;

namespace Ericsson.Core.Business.EPiForms;

public class MyGnuPGContext : GnuPGContext
{
    protected override string GetPasswordForKey(PgpSecretKey key)
    {
        return "";
    }
}