namespace System.Threading;

[IsReadOnly]
[Token(Token = "0x20001DC")]
public struct CancellationTokenRegistration : IEquatable<CancellationTokenRegistration>, IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000902")]
	private readonly CancellationCallbackInfo m_callbackInfo; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000903")]
	private readonly SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> m_registrationInfo; //Field offset: 0x8

	[Address(RVA = "0x12F9570", Offset = "0x12F9570", Length = "0xC")]
	[Token(Token = "0x6001128")]
	internal CancellationTokenRegistration(CancellationCallbackInfo callbackInfo, SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> registrationInfo) { }

	[Address(RVA = "0x12F95F8", Offset = "0x12F95F8", Length = "0x94")]
	[Token(Token = "0x600112A")]
	public override void Dispose() { }

	[Address(RVA = "0x12F9748", Offset = "0x12F9748", Length = "0x90")]
	[Token(Token = "0x600112B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12F97D8", Offset = "0x12F97D8", Length = "0x80")]
	[Token(Token = "0x600112C")]
	public override bool Equals(CancellationTokenRegistration other) { }

	[Address(RVA = "0x12F9858", Offset = "0x12F9858", Length = "0x90")]
	[Token(Token = "0x600112D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12F957C", Offset = "0x12F957C", Length = "0x7C")]
	[Token(Token = "0x6001129")]
	public bool Unregister() { }

}

