namespace System.Text;

[Token(Token = "0x2000276")]
public sealed class DecoderReplacementFallback : DecoderFallback, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AD4")]
	private string _strDefault; //Field offset: 0x10

	[Token(Token = "0x1700020C")]
	public string DefaultString
	{
		[Address(RVA = "0x1318E58", Offset = "0x1318E58", Length = "0x8")]
		[Token(Token = "0x60014EA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700020D")]
	public virtual int MaxCharCount
	{
		[Address(RVA = "0x1318EF4", Offset = "0x1318EF4", Length = "0x18")]
		[Token(Token = "0x60014EC")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1317ADC", Offset = "0x1317ADC", Length = "0x48")]
	[Token(Token = "0x60014E6")]
	public DecoderReplacementFallback() { }

	[Address(RVA = "0x1318CF8", Offset = "0x1318CF8", Length = "0x104")]
	[Token(Token = "0x60014E7")]
	internal DecoderReplacementFallback(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1318B74", Offset = "0x1318B74", Length = "0x184")]
	[Token(Token = "0x60014E9")]
	public DecoderReplacementFallback(string replacement) { }

	[Address(RVA = "0x1318E60", Offset = "0x1318E60", Length = "0x58")]
	[Token(Token = "0x60014EB")]
	public virtual DecoderFallbackBuffer CreateFallbackBuffer() { }

	[Address(RVA = "0x1318F0C", Offset = "0x1318F0C", Length = "0x74")]
	[Token(Token = "0x60014ED")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x1318E58", Offset = "0x1318E58", Length = "0x8")]
	[Token(Token = "0x60014EA")]
	public string get_DefaultString() { }

	[Address(RVA = "0x1318EF4", Offset = "0x1318EF4", Length = "0x18")]
	[Token(Token = "0x60014EC")]
	public virtual int get_MaxCharCount() { }

	[Address(RVA = "0x1318F80", Offset = "0x1318F80", Length = "0x1C")]
	[Token(Token = "0x60014EE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1318DFC", Offset = "0x1318DFC", Length = "0x5C")]
	[Token(Token = "0x60014E8")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

