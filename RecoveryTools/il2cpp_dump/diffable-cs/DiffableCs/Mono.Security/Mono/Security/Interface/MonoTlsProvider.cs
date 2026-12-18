namespace Mono.Security.Interface;

[Token(Token = "0x2000030")]
public abstract class MonoTlsProvider
{

	[Token(Token = "0x17000062")]
	public abstract Guid ID
	{
		[Token(Token = "0x600012F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000063")]
	public abstract string Name
	{
		[Token(Token = "0x6000130")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000067")]
	public abstract SslProtocols SupportedProtocols
	{
		[Token(Token = "0x6000134")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000068")]
	internal abstract bool SupportsCleanShutdown
	{
		[Token(Token = "0x6000135")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x17000065")]
	public abstract bool SupportsConnectionInfo
	{
		[Token(Token = "0x6000132")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000066")]
	public abstract bool SupportsMonoExtensions
	{
		[Token(Token = "0x6000133")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000064")]
	public abstract bool SupportsSslStream
	{
		[Token(Token = "0x6000131")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1108E88", Offset = "0x1108E88", Length = "0x8")]
	[Token(Token = "0x600012E")]
	internal MonoTlsProvider() { }

	[Token(Token = "0x600012F")]
	public abstract Guid get_ID() { }

	[Token(Token = "0x6000130")]
	public abstract string get_Name() { }

	[Token(Token = "0x6000134")]
	public abstract SslProtocols get_SupportedProtocols() { }

	[Token(Token = "0x6000135")]
	internal abstract bool get_SupportsCleanShutdown() { }

	[Token(Token = "0x6000132")]
	public abstract bool get_SupportsConnectionInfo() { }

	[Token(Token = "0x6000133")]
	public abstract bool get_SupportsMonoExtensions() { }

	[Token(Token = "0x6000131")]
	public abstract bool get_SupportsSslStream() { }

}

