namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000E0")]
public struct JEnumerable : IEnumerable<T>, IEnumerable, IEquatable<JEnumerable`1<T>>
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	[Token(Token = "0x400033B")]
	public static readonly JEnumerable<T> Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400033C")]
	private readonly IEnumerable<T> _enumerable; //Field offset: 0x0

	[Address(RVA = "0x10026F4", Offset = "0x10026F4", Length = "0x118")]
	[Token(Token = "0x6000699")]
	private static JEnumerable`1() { }

	[Address(RVA = "0x100237C", Offset = "0x100237C", Length = "0x60")]
	[Token(Token = "0x6000693")]
	public JEnumerable`1(IEnumerable<T> enumerable) { }

	[Address(RVA = "0x10025A8", Offset = "0x10025A8", Length = "0xC")]
	[Token(Token = "0x6000696")]
	public override bool Equals(JEnumerable<T> other) { }

	[Address(RVA = "0x10025B4", Offset = "0x10025B4", Length = "0x128")]
	[NullableContext(2)]
	[Token(Token = "0x6000697")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x10023DC", Offset = "0x10023DC", Length = "0x150")]
	[Token(Token = "0x6000694")]
	public override IEnumerator<T> GetEnumerator() { }

	[Address(RVA = "0x10026DC", Offset = "0x10026DC", Length = "0x18")]
	[Token(Token = "0x6000698")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x100252C", Offset = "0x100252C", Length = "0x7C")]
	[Token(Token = "0x6000695")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

