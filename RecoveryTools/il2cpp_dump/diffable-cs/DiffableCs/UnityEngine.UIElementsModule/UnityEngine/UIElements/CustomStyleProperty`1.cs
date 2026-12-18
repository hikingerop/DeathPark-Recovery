namespace UnityEngine.UIElements;

[Token(Token = "0x20002D0")]
public struct CustomStyleProperty : IEquatable<CustomStyleProperty`1<T>>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B59")]
	private string <name>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000410")]
	public private string name
	{
		[Address(RVA = "0xFB7BD4", Offset = "0xFB7BD4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6001424")]
		 get { } //Length: 8
		[Address(RVA = "0xFB7BDC", Offset = "0xFB7BDC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001425")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xFB7BE4", Offset = "0xFB7BE4", Length = "0xF4")]
	[Token(Token = "0x6001426")]
	public CustomStyleProperty`1(string propertyName) { }

	[Address(RVA = "0xFB7CD8", Offset = "0xFB7CD8", Length = "0xF4")]
	[Token(Token = "0x6001427")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0xFB7DCC", Offset = "0xFB7DCC", Length = "0x60")]
	[Token(Token = "0x6001428")]
	public override bool Equals(CustomStyleProperty<T> other) { }

	[Address(RVA = "0xFB7BD4", Offset = "0xFB7BD4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6001424")]
	public string get_name() { }

	[Address(RVA = "0xFB7E2C", Offset = "0xFB7E2C", Length = "0x3C")]
	[Token(Token = "0x6001429")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0xFB7BDC", Offset = "0xFB7BDC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001425")]
	private void set_name(string value) { }

}

