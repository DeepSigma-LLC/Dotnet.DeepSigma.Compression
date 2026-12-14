namespace DeepSigma.Compression.Abstraction;

public interface ICompressionProvider
{
    public string Algorithm { get; }

    public Stream CreateCompressionStream(Stream destination, bool leaveOpen = false);

    public  Stream CreateDecompressionStream(Stream source, bool leaveOpen = false);
}
