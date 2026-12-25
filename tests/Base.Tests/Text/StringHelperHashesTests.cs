using Base.Text;

namespace Base.Tests.Text;

public class StringHelperHashesTests
{
    // Feste Erwartungswerte: Nur so fällt auf, wenn der Hash zwischen Programmstarts wechselt
    [Theory]
    [InlineData("abc", "BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD")]
    [InlineData("The quick brown fox jumps over the lazy dog", "D7A8FBB307D7809469CA9ABCB0082E4F8D5651E46D3CDB762D02D0BF37C9E592")]
    public void GenerateHash_LiefertStabilenSha256(string input, string expected)
    {
        Assert.Equal(expected, StringHelper.GenerateHash(input));
    }

    [Fact]
    public void GenerateHash_Umlaute_WerdenAlsUtf8Gehasht()
    {
        var expected = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData([0xC3, 0xBC]));

        Assert.Equal(expected, StringHelper.GenerateHash("ü"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void GenerateHash_LeereEingabe_WirdUnveraendertZurueckgegeben(string? input)
    {
        Assert.Equal(input, StringHelper.GenerateHash(input!));
    }
}
