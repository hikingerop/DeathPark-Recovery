namespace System.Collections.Specialized;

[Token(Token = "0x2000192")]
internal class CompatibleComparer : IEqualityComparer
{
	[Token(Token = "0x40005DA")]
	private static IComparer defaultComparer; //Field offset: 0x0
	[Token(Token = "0x40005DC")]
	private static IHashCodeProvider defaultHashProvider; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005D9")]
	private IComparer _comparer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005DB")]
	private IHashCodeProvider _hcp; //Field offset: 0x18

	[Token(Token = "0x170001F3")]
	public IComparer Comparer
	{
		[Address(RVA = "0x1748990", Offset = "0x1748990", Length = "0x8")]
		[Token(Token = "0x60009EF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F5")]
	public static IComparer DefaultComparer
	{
		[Address(RVA = "0x1747668", Offset = "0x1747668", Length = "0xD4")]
		[Token(Token = "0x60009F1")]
		 get { } //Length: 212
	}

	[Token(Token = "0x170001F6")]
	public static IHashCodeProvider DefaultHashCodeProvider
	{
		[Address(RVA = "0x1747590", Offset = "0x1747590", Length = "0xD8")]
		[Token(Token = "0x60009F2")]
		 get { } //Length: 216
	}

	[Token(Token = "0x170001F4")]
	public IHashCodeProvider HashCodeProvider
	{
		[Address(RVA = "0x1748998", Offset = "0x1748998", Length = "0x8")]
		[Token(Token = "0x60009F0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1747E88", Offset = "0x1747E88", Length = "0x2C")]
	[Token(Token = "0x60009EC")]
	internal CompatibleComparer(IComparer comparer, IHashCodeProvider hashCodeProvider) { }

	[Address(RVA = "0x1748688", Offset = "0x1748688", Length = "0x200")]
	[Token(Token = "0x60009ED")]
	public override bool Equals(object a, object b) { }

	[Address(RVA = "0x1748990", Offset = "0x1748990", Length = "0x8")]
	[Token(Token = "0x60009EF")]
	public IComparer get_Comparer() { }

	[Address(RVA = "0x1747668", Offset = "0x1747668", Length = "0xD4")]
	[Token(Token = "0x60009F1")]
	public static IComparer get_DefaultComparer() { }

	[Address(RVA = "0x1747590", Offset = "0x1747590", Length = "0xD8")]
	[Token(Token = "0x60009F2")]
	public static IHashCodeProvider get_DefaultHashCodeProvider() { }

	[Address(RVA = "0x1748998", Offset = "0x1748998", Length = "0x8")]
	[Token(Token = "0x60009F0")]
	public IHashCodeProvider get_HashCodeProvider() { }

	[Address(RVA = "0x1748888", Offset = "0x1748888", Length = "0x108")]
	[Token(Token = "0x60009EE")]
	public override int GetHashCode(object obj) { }

}

