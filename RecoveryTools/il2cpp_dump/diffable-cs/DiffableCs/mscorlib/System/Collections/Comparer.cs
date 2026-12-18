namespace System.Collections;

[Token(Token = "0x2000572")]
public sealed class Comparer : IComparer, ISerializable
{
	[Token(Token = "0x4001701")]
	public static readonly Comparer Default; //Field offset: 0x0
	[Token(Token = "0x4001702")]
	public static readonly Comparer DefaultInvariant; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001700")]
	private CompareInfo _compareInfo; //Field offset: 0x10

	[Address(RVA = "0x1245040", Offset = "0x1245040", Length = "0xC0")]
	[Token(Token = "0x6002858")]
	private static Comparer() { }

	[Address(RVA = "0x1244BB8", Offset = "0x1244BB8", Length = "0x84")]
	[Token(Token = "0x6002854")]
	public Comparer(CultureInfo culture) { }

	[Address(RVA = "0x1244C3C", Offset = "0x1244C3C", Length = "0x168")]
	[Token(Token = "0x6002855")]
	private Comparer(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1244E44", Offset = "0x1244E44", Length = "0x1FC")]
	[Token(Token = "0x6002857")]
	public override int Compare(object a, object b) { }

	[Address(RVA = "0x1244DA4", Offset = "0x1244DA4", Length = "0xA0")]
	[Token(Token = "0x6002856")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

