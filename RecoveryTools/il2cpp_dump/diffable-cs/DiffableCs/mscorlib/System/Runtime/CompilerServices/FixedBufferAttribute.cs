namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets::Field (256), Inherited = False)]
[Token(Token = "0x2000450")]
public sealed class FixedBufferAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011AE")]
	private readonly Type <ElementType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40011AF")]
	private readonly int <Length>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170003F7")]
	public Type ElementType
	{
		[Address(RVA = "0x11DA4D0", Offset = "0x11DA4D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600200C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003F8")]
	public int Length
	{
		[Address(RVA = "0x11DA4D8", Offset = "0x11DA4D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600200D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11DA4A0", Offset = "0x11DA4A0", Length = "0x30")]
	[Token(Token = "0x600200B")]
	public FixedBufferAttribute(Type elementType, int length) { }

	[Address(RVA = "0x11DA4D0", Offset = "0x11DA4D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600200C")]
	public Type get_ElementType() { }

	[Address(RVA = "0x11DA4D8", Offset = "0x11DA4D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600200D")]
	public int get_Length() { }

}

