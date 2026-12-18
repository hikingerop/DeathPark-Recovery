namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000EB")]
internal abstract class X509ChainImpl : IDisposable
{

	[Token(Token = "0x17000111")]
	public abstract X509ChainElementCollection ChainElements
	{
		[Token(Token = "0x600058C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000112")]
	public abstract X509ChainPolicy ChainPolicy
	{
		[Token(Token = "0x600058D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000110")]
	public abstract bool IsValid
	{
		[Token(Token = "0x600058A")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x170BF0C", Offset = "0x170BF0C", Length = "0x8")]
	[Token(Token = "0x6000594")]
	protected X509ChainImpl() { }

	[Token(Token = "0x600058F")]
	public abstract void AddStatus(X509ChainStatusFlags errorCode) { }

	[Token(Token = "0x600058E")]
	public abstract bool Build(X509Certificate2 certificate) { }

	[Address(RVA = "0x170B080", Offset = "0x170B080", Length = "0x6C")]
	[Token(Token = "0x6000591")]
	public override void Dispose() { }

	[Address(RVA = "0x170BE78", Offset = "0x170BE78", Length = "0x4")]
	[Token(Token = "0x6000592")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x170BE7C", Offset = "0x170BE7C", Length = "0x90")]
	[Token(Token = "0x6000593")]
	protected virtual void Finalize() { }

	[Token(Token = "0x600058C")]
	public abstract X509ChainElementCollection get_ChainElements() { }

	[Token(Token = "0x600058D")]
	public abstract X509ChainPolicy get_ChainPolicy() { }

	[Token(Token = "0x600058A")]
	public abstract bool get_IsValid() { }

	[Token(Token = "0x6000590")]
	public abstract void Reset() { }

	[Address(RVA = "0x170BDBC", Offset = "0x170BDBC", Length = "0x3C")]
	[Token(Token = "0x600058B")]
	protected void ThrowIfContextInvalid() { }

}

