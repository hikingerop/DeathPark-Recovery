namespace System.ComponentModel;

[AttributeUsage(708)]
[Token(Token = "0x2000100")]
public class DisplayNameAttribute : Attribute
{
	[Token(Token = "0x40004AC")]
	public static readonly DisplayNameAttribute Default; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004AD")]
	private string <DisplayNameValue>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000137")]
	public override string DisplayName
	{
		[Address(RVA = "0x1713350", Offset = "0x1713350", Length = "0x8")]
		[Token(Token = "0x600062F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000138")]
	protected string DisplayNameValue
	{
		[Address(RVA = "0x1713358", Offset = "0x1713358", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000630")]
		 get { } //Length: 8
		[Address(RVA = "0x1713360", Offset = "0x1713360", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000631")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17134B8", Offset = "0x17134B8", Length = "0x74")]
	[Token(Token = "0x6000635")]
	private static DisplayNameAttribute() { }

	[Address(RVA = "0x17132F0", Offset = "0x17132F0", Length = "0x38")]
	[Token(Token = "0x600062D")]
	public DisplayNameAttribute() { }

	[Address(RVA = "0x1713328", Offset = "0x1713328", Length = "0x28")]
	[Token(Token = "0x600062E")]
	public DisplayNameAttribute(string displayName) { }

	[Address(RVA = "0x1713368", Offset = "0x1713368", Length = "0xC0")]
	[Token(Token = "0x6000632")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1713350", Offset = "0x1713350", Length = "0x8")]
	[Token(Token = "0x600062F")]
	public override string get_DisplayName() { }

	[Address(RVA = "0x1713358", Offset = "0x1713358", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000630")]
	protected string get_DisplayNameValue() { }

	[Address(RVA = "0x1713428", Offset = "0x1713428", Length = "0x28")]
	[Token(Token = "0x6000633")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1713450", Offset = "0x1713450", Length = "0x68")]
	[Token(Token = "0x6000634")]
	public virtual bool IsDefaultAttribute() { }

	[Address(RVA = "0x1713360", Offset = "0x1713360", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000631")]
	protected void set_DisplayNameValue(string value) { }

}

