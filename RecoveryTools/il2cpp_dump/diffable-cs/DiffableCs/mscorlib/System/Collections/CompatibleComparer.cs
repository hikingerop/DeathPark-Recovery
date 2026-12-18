namespace System.Collections;

[Token(Token = "0x2000584")]
internal sealed class CompatibleComparer : IEqualityComparer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001719")]
	private readonly IHashCodeProvider _hcp; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400171A")]
	private readonly IComparer _comparer; //Field offset: 0x18

	[Token(Token = "0x17000628")]
	internal IComparer Comparer
	{
		[Address(RVA = "0x12465F4", Offset = "0x12465F4", Length = "0x8")]
		[Token(Token = "0x60028AB")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000627")]
	internal IHashCodeProvider HashCodeProvider
	{
		[Address(RVA = "0x12465EC", Offset = "0x12465EC", Length = "0x8")]
		[Token(Token = "0x60028AA")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x12465C0", Offset = "0x12465C0", Length = "0x2C")]
	[Token(Token = "0x60028A9")]
	internal CompatibleComparer(IHashCodeProvider hashCodeProvider, IComparer comparer) { }

	[Address(RVA = "0x1246614", Offset = "0x1246614", Length = "0x1C0")]
	[Token(Token = "0x60028AD")]
	public int Compare(object a, object b) { }

	[Address(RVA = "0x12465FC", Offset = "0x12465FC", Length = "0x18")]
	[Token(Token = "0x60028AC")]
	public override bool Equals(object a, object b) { }

	[Address(RVA = "0x12465F4", Offset = "0x12465F4", Length = "0x8")]
	[Token(Token = "0x60028AB")]
	internal IComparer get_Comparer() { }

	[Address(RVA = "0x12465EC", Offset = "0x12465EC", Length = "0x8")]
	[Token(Token = "0x60028AA")]
	internal IHashCodeProvider get_HashCodeProvider() { }

	[Address(RVA = "0x12467D4", Offset = "0x12467D4", Length = "0x108")]
	[Token(Token = "0x60028AE")]
	public override int GetHashCode(object obj) { }

}

