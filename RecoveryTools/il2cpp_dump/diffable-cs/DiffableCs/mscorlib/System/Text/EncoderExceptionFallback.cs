namespace System.Text;

[Token(Token = "0x200027B")]
public sealed class EncoderExceptionFallback : EncoderFallback
{

	[Token(Token = "0x17000215")]
	public virtual int MaxCharCount
	{
		[Address(RVA = "0x131A070", Offset = "0x131A070", Length = "0x8")]
		[Token(Token = "0x6001510")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x131A00C", Offset = "0x131A00C", Length = "0x8")]
	[Token(Token = "0x600150E")]
	public EncoderExceptionFallback() { }

	[Address(RVA = "0x131A014", Offset = "0x131A014", Length = "0x54")]
	[Token(Token = "0x600150F")]
	public virtual EncoderFallbackBuffer CreateFallbackBuffer() { }

	[Address(RVA = "0x131A078", Offset = "0x131A078", Length = "0x5C")]
	[Token(Token = "0x6001511")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x131A070", Offset = "0x131A070", Length = "0x8")]
	[Token(Token = "0x6001510")]
	public virtual int get_MaxCharCount() { }

	[Address(RVA = "0x131A0D4", Offset = "0x131A0D4", Length = "0x8")]
	[Token(Token = "0x6001512")]
	public virtual int GetHashCode() { }

}

