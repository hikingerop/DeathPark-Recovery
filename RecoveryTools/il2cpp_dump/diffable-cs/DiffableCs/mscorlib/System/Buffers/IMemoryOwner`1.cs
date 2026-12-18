namespace System.Buffers;

[Token(Token = "0x20005FC")]
public interface IMemoryOwner : IDisposable
{

	[Token(Token = "0x1700072F")]
	public Memory<T> Memory
	{
		[Token(Token = "0x6002CF2")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6002CF2")]
	public Memory<T> get_Memory() { }

}

