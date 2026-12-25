using System.Text;

namespace Base.Tests.Helpers;

public class StreamHelperTests
{
    private const string Text = "Grüße aus der Testumgebung";

    [Fact]
    public void ToString_StreamLiefertTeilmengen_LiestVollstaendig()
    {
        using var stream = new PartialReadStream(Encoding.UTF8.GetBytes(Text));

        Assert.Equal(Text, StreamHelper.ToString(stream));
    }

    [Fact]
    public void ToArray_StreamLiefertTeilmengen_LiestVollstaendig()
    {
        var bytes = Encoding.UTF8.GetBytes(Text);
        using var stream = new PartialReadStream(bytes);

        Assert.Equal(bytes, StreamHelper.ToArray(stream));
    }

    [Fact]
    public void ToArray_PositionAmEnde_LiestAbAnfang()
    {
        using var stream = new MemoryStream([1, 2, 3]);
        stream.Position = 3;

        Assert.Equal([1, 2, 3], StreamHelper.ToArray(stream));
    }

    [Fact]
    public void LeererStream_LiefertLeeresErgebnis()
    {
        using var stream = new MemoryStream();

        Assert.Equal(string.Empty, StreamHelper.ToString(stream));
        Assert.Empty(StreamHelper.ToArray(stream));
    }

    [Fact]
    public void FromString_ToString_ErgibtOriginal()
    {
        using var stream = StreamHelper.FromString(Text);

        Assert.Equal(Text, StreamHelper.ToString(stream));
    }

    [Fact]
    public void ToFile_FromFile_ErgibtOriginalUndGibtDateiFrei()
    {
        var fileName = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            var bytes = new byte[200_000];
            new Random(1).NextBytes(bytes);

            Assert.True(StreamHelper.ToFile(new MemoryStream(bytes), fileName));
            using var stream = StreamHelper.FromFile(fileName);

            Assert.Equal(0, stream.Position);
            Assert.Equal(bytes, StreamHelper.ToArray(stream));

            // Exklusives Öffnen gelingt nur, wenn FromFile die Datei geschlossen hat
            using var exclusive = new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    /// <summary>
    /// Liefert pro Aufruf höchstens 3 Bytes, wie es z. B. bei Netzwerk-Streams vorkommt.
    /// </summary>
    private sealed class PartialReadStream(byte[] buffer) : MemoryStream(buffer)
    {
        public override int Read(byte[] buffer, int offset, int count) => base.Read(buffer, offset, Math.Min(count, 3));
    }
}
