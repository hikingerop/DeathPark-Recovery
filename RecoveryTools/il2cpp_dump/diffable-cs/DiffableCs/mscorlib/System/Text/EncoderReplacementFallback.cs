namespace System.Text;

[Token(Token = "0x2000281")]
public sealed class EncoderReplacementFallback : EncoderFallback, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AF3")]
	private string _strDefault; //Field offset: 0x10

	[Token(Token = "0x1700021E")]
	public string DefaultString
	{
		[Address(RVA = "0x114AE6C", Offset = "0x114AE6C", Length = "0x8")]
		[Token(Token = "0x600153E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700021F")]
	public virtual int MaxCharCount
	{
		[Address(RVA = "0x114AF14", Offset = "0x114AF14", Length = "0x18")]
		[Token(Token = "0x6001540")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x114AB40", Offset = "0x114AB40", Length = "0x48")]
	[Token(Token = "0x600153A")]
	public EncoderReplacementFallback() { }

	[Address(RVA = "0x114AD0C", Offset = "0x114AD0C", Length = "0x104")]
	[Token(Token = "0x600153B")]
	internal EncoderReplacementFallback(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x114AB88", Offset = "0x114AB88", Length = "0x184")]
	[Token(Token = "0x600153D")]
	public EncoderReplacementFallback(string replacement) { }

	[Address(RVA = "0x114AE74", Offset = "0x114AE74", Length = "0x58")]
	[Token(Token = "0x600153F")]
	public virtual EncoderFallbackBuffer CreateFallbackBuffer() { }

	[Address(RVA = "0x114AF2C", Offset = "0x114AF2C", Length = "0x74")]
	[Token(Token = "0x6001541")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x114AE6C", Offset = "0x114AE6C", Length = "0x8")]
	[Token(Token = "0x600153E")]
	public string get_DefaultString() { }

	[Address(RVA = "0x114AF14", Offset = "0x114AF14", Length = "0x18")]
	[Token(Token = "0x6001540")]
	public virtual int get_MaxCharCount() { }

	[Address(RVA = "0x114AFA0", Offset = "0x114AFA0", Length = "0x1C")]
	[Token(Token = "0x6001542")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x114AE10", Offset = "0x114AE10", Length = "0x5C")]
	[Token(Token = "0x600153C")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

