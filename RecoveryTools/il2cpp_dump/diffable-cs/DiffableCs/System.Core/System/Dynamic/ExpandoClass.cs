namespace System.Dynamic;

[Token(Token = "0x2000265")]
internal class ExpandoClass
{
	[Token(Token = "0x400044B")]
	internal static readonly ExpandoClass Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000448")]
	private readonly String[] _keys; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000449")]
	private readonly int _hashCode; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400044A")]
	private Dictionary<Int32, List`1<WeakReference>> _transitions; //Field offset: 0x20

	[Token(Token = "0x17000264")]
	internal String[] Keys
	{
		[Address(RVA = "0x1418DB0", Offset = "0x1418DB0", Length = "0x8")]
		[Token(Token = "0x6000BD0")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1418DB8", Offset = "0x1418DB8", Length = "0x58")]
	[Token(Token = "0x6000BD1")]
	private static ExpandoClass() { }

	[Address(RVA = "0x141855C", Offset = "0x141855C", Length = "0xB0")]
	[Token(Token = "0x6000BC9")]
	internal ExpandoClass() { }

	[Address(RVA = "0x141860C", Offset = "0x141860C", Length = "0x30")]
	[Token(Token = "0x6000BCA")]
	internal ExpandoClass(String[] keys, int hashCode) { }

	[Address(RVA = "0x141863C", Offset = "0x141863C", Length = "0x38C")]
	[Token(Token = "0x6000BCB")]
	internal ExpandoClass FindNewClass(string newKey) { }

	[Address(RVA = "0x1418DB0", Offset = "0x1418DB0", Length = "0x8")]
	[Token(Token = "0x6000BD0")]
	internal String[] get_Keys() { }

	[Address(RVA = "0x14189C8", Offset = "0x14189C8", Length = "0x134")]
	[Token(Token = "0x6000BCC")]
	private List<WeakReference> GetTransitionList(int hashCode) { }

	[Address(RVA = "0x1418AFC", Offset = "0x1418AFC", Length = "0x10")]
	[Token(Token = "0x6000BCD")]
	internal int GetValueIndex(string name, bool caseInsensitive, ExpandoObject obj) { }

	[Address(RVA = "0x1418B0C", Offset = "0x1418B0C", Length = "0x188")]
	[Token(Token = "0x6000BCF")]
	private int GetValueIndexCaseInsensitive(string name, ExpandoObject obj) { }

	[Address(RVA = "0x1418C94", Offset = "0x1418C94", Length = "0x74")]
	[Token(Token = "0x6000BCE")]
	internal int GetValueIndexCaseSensitive(string name) { }

}

