using Org.BouncyCastle.Bcpg.OpenPgp;
using System.IO;
using System;
using System.Linq;
using System.Text;

namespace Ericsson.Core.Helpers;

public static class PgpHelper
{
    public static PgpPublicKey ReadPublicKeyFromText(string content)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(content);

        MemoryStream keyIn = new MemoryStream(bytes);

        using Stream inputStream = PgpUtilities.GetDecoderStream(keyIn);

        PgpPublicKeyRingBundle publicKeyRingBundle = new PgpPublicKeyRingBundle(inputStream);

        PgpPublicKey foundKey = GetFirstPublicKey(publicKeyRingBundle);

        if (foundKey != null)

            return foundKey;

        throw new ArgumentException("No encryption key found in public key ring.");
    }

    private static PgpPublicKey GetFirstPublicKey(PgpPublicKeyRingBundle publicKeyRingBundle)
    {
        foreach (PgpPublicKeyRing kRing in publicKeyRingBundle.GetKeyRings())
        {
            PgpPublicKey key = kRing
                .GetPublicKeys()
                .Cast<PgpPublicKey>()
                .FirstOrDefault(k => k.IsEncryptionKey);

            if (key != null)
                return key;
        }

        return null;

    }
}