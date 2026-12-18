namespace System.Runtime.CompilerServices;

[Token(Token = "0x200045D")]
public sealed class RuntimeWrappedException : Exception
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40011B3")]
	private object _wrappedException; //Field offset: 0x90

	[Token(Token = "0x170003FE")]
	public object WrappedException
	{
		[Address(RVA = "0x11DA8C4", Offset = "0x11DA8C4", Length = "0x8")]
		[Token(Token = "0x6002023")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11DA6A0", Offset = "0x11DA6A0", Length = "0x90")]
	[Token(Token = "0x6002020")]
	public RuntimeWrappedException(object thrownObject) { }

	[Address(RVA = "0x11DA730", Offset = "0x11DA730", Length = "0xE0")]
	[Token(Token = "0x6002021")]
	private RuntimeWrappedException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11DA8CC", Offset = "0x11DA8CC", Length = "0x38")]
	[Token(Token = "0x6002024")]
	internal RuntimeWrappedException() { }

	[Address(RVA = "0x11DA8C4", Offset = "0x11DA8C4", Length = "0x8")]
	[Token(Token = "0x6002023")]
	public object get_WrappedException() { }

	[Address(RVA = "0x11DA810", Offset = "0x11DA810", Length = "0xB4")]
	[Token(Token = "0x6002022")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

