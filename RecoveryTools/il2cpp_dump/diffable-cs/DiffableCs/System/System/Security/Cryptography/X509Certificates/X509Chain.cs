namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000E7")]
public class X509Chain : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000459")]
	private X509ChainImpl impl; //Field offset: 0x10

	[Token(Token = "0x17000105")]
	public X509ChainElementCollection ChainElements
	{
		[Address(RVA = "0x170AF70", Offset = "0x170AF70", Length = "0x2C")]
		[Token(Token = "0x600056A")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000106")]
	public X509ChainPolicy ChainPolicy
	{
		[Address(RVA = "0x170AF9C", Offset = "0x170AF9C", Length = "0x2C")]
		[Token(Token = "0x600056B")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000104")]
	internal X509ChainImpl Impl
	{
		[Address(RVA = "0x170ADF8", Offset = "0x170ADF8", Length = "0x1C")]
		[Token(Token = "0x6000565")]
		internal get { } //Length: 28
	}

	[Address(RVA = "0x170AE54", Offset = "0x170AE54", Length = "0x24")]
	[Token(Token = "0x6000566")]
	public X509Chain() { }

	[Address(RVA = "0x170AE78", Offset = "0x170AE78", Length = "0x30")]
	[Token(Token = "0x6000567")]
	public X509Chain(bool useMachineContext) { }

	[Address(RVA = "0x170AF00", Offset = "0x170AF00", Length = "0x30")]
	[Token(Token = "0x6000568")]
	internal X509Chain(X509ChainImpl impl) { }

	[Address(RVA = "0x170AF30", Offset = "0x170AF30", Length = "0x40")]
	[MonoTODO("Mono's X509Chain is fully managed. All handles are invalid.")]
	[Token(Token = "0x6000569")]
	public X509Chain(IntPtr chainContext) { }

	[Address(RVA = "0x1709B48", Offset = "0x1709B48", Length = "0x3C")]
	[MonoTODO("Not totally RFC3280 compliant, but neither is MS implementation...")]
	[Token(Token = "0x600056C")]
	public bool Build(X509Certificate2 certificate) { }

	[Address(RVA = "0x1709AE4", Offset = "0x1709AE4", Length = "0x64")]
	[Token(Token = "0x600056E")]
	public static X509Chain Create() { }

	[Address(RVA = "0x170AFF4", Offset = "0x170AFF4", Length = "0x6C")]
	[Token(Token = "0x600056F")]
	public override void Dispose() { }

	[Address(RVA = "0x170B060", Offset = "0x170B060", Length = "0x20")]
	[Token(Token = "0x6000570")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x170B0EC", Offset = "0x170B0EC", Length = "0x90")]
	[Token(Token = "0x6000571")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x170AF70", Offset = "0x170AF70", Length = "0x2C")]
	[Token(Token = "0x600056A")]
	public X509ChainElementCollection get_ChainElements() { }

	[Address(RVA = "0x170AF9C", Offset = "0x170AF9C", Length = "0x2C")]
	[Token(Token = "0x600056B")]
	public X509ChainPolicy get_ChainPolicy() { }

	[Address(RVA = "0x170ADF8", Offset = "0x170ADF8", Length = "0x1C")]
	[Token(Token = "0x6000565")]
	internal X509ChainImpl get_Impl() { }

	[Address(RVA = "0x170AFC8", Offset = "0x170AFC8", Length = "0x2C")]
	[Token(Token = "0x600056D")]
	public void Reset() { }

}

