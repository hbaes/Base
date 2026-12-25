using System.Security.Cryptography;
using Base.Text;

namespace Base.Tests.Text;

public class StringHelperEncryptionTests
{
    private readonly byte[] _key = StringHelper.GenerateEncryptionKey();

    [Theory]
    [InlineData("a")]
    [InlineData("Grüße, 日本 🙂")]
    public void EncryptDecrypt_ErgibtOriginal(string source)
    {
        var encrypted = StringHelper.EncryptString(source, _key);

        Assert.NotEqual(source, encrypted);
        Assert.Equal(source, StringHelper.DecryptString(encrypted, _key));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void LeereEingabe_WirdUnveraendertZurueckgegeben(string? source)
    {
        Assert.Equal(source, StringHelper.EncryptString(source!, _key));
        Assert.Equal(source, StringHelper.DecryptString(source!, _key));
    }

    [Fact]
    public void Encrypt_GleicherText_ErgibtVerschiedeneWerte()
    {
        Assert.NotEqual(StringHelper.EncryptString("Text", _key), StringHelper.EncryptString("Text", _key));
    }

    [Fact]
    public void Decrypt_FalscherSchluessel_Wirft()
    {
        var encrypted = StringHelper.EncryptString("Text", _key);

        Assert.ThrowsAny<CryptographicException>(() => StringHelper.DecryptString(encrypted, StringHelper.GenerateEncryptionKey()));
    }

    [Fact]
    public void Decrypt_JedesVeraenderteByte_Wirft()
    {
        var data = Convert.FromBase64String(StringHelper.EncryptString("Text", _key));

        for (var i = 0; i < data.Length; i++)
        {
            var modified = (byte[])data.Clone();
            modified[i] ^= 1;

            Assert.ThrowsAny<CryptographicException>(() => StringHelper.DecryptString(Convert.ToBase64String(modified), _key));
        }
    }

    [Fact]
    public void Decrypt_ZuKurzeDaten_Wirft()
    {
        Assert.ThrowsAny<CryptographicException>(() => StringHelper.DecryptString(Convert.ToBase64String([1, 2, 3]), _key));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    [InlineData(33)]
    public void FalscheSchluessellaenge_Wirft(int length)
    {
        Assert.Throws<ArgumentException>(() => StringHelper.EncryptString("Text", new byte[length]));
        Assert.Throws<ArgumentException>(() => StringHelper.DecryptString("Text", new byte[length]));
    }

    [Fact]
    public void SchluesselNull_Wirft()
    {
        Assert.Throws<ArgumentNullException>(() => StringHelper.EncryptString("Text", null!));
        Assert.Throws<ArgumentNullException>(() => StringHelper.DecryptString("Text", null!));
    }

#pragma warning disable CS0618 // Altdaten müssen lesbar bleiben
    // Referenzwert unabhängig von StringHelper berechnet
    private const string LegacyEncrypted = "PNUDOce0npj20POuzaNwV6+wlDwHdrqo";

    [Fact]
    public void Altdaten_BleibenLesbarUndLassenSichUmstellen()
    {
        var plain = StringHelper.DecryptString(LegacyEncrypted);

        Assert.Equal("Grüße aus Altdaten", plain);
        Assert.Equal(plain, StringHelper.DecryptString(StringHelper.EncryptString(plain, _key), _key));
    }

    [Fact]
    public void AltdatenMitNeuerMethode_Wirft()
    {
        Assert.ThrowsAny<CryptographicException>(() => StringHelper.DecryptString(LegacyEncrypted, _key));
    }
#pragma warning restore CS0618
}
