namespace RuStore.PayClient;

[Token(Token = "0x2000018")]
public abstract class BaseValue
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400003C")]
	private readonly T <value>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000006")]
	public T value
	{
		[Address(RVA = "0xF9F2A4", Offset = "0xF9F2A4", Length = "0x3C")]
		[CompilerGenerated]
		[Token(Token = "0x600003A")]
		 get { } //Length: 60
	}

	[Address(RVA = "0xF9F2E0", Offset = "0xF9F2E0", Length = "0xCC")]
	[Token(Token = "0x600003B")]
	protected BaseValue`1(T value) { }

	[Address(RVA = "0xF9F3AC", Offset = "0xF9F3AC", Length = "0x1C0")]
	[Token(Token = "0x600003C")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0xF9F2A4", Offset = "0xF9F2A4", Length = "0x3C")]
	[CompilerGenerated]
	[Token(Token = "0x600003A")]
	public T get_value() { }

	[Address(RVA = "0xF9F56C", Offset = "0xF9F56C", Length = "0x1A4")]
	[Token(Token = "0x600003D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0xF9F710", Offset = "0xF9F710", Length = "0x148")]
	[Token(Token = "0x600003E")]
	public virtual string ToString() { }

}

