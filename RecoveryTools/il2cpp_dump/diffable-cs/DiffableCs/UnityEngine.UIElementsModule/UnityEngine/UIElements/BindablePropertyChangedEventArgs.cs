namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x2000044")]
public struct BindablePropertyChangedEventArgs
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000146")]
	private readonly BindingId m_PropertyName; //Field offset: 0x0

	[Token(Token = "0x17000041")]
	public BindingId propertyName
	{
		[Address(RVA = "0x1B37050", Offset = "0x1B37050", Length = "0x10")]
		[Token(Token = "0x6000201")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1B37048", Offset = "0x1B37048", Length = "0x8")]
	[Token(Token = "0x6000200")]
	public BindablePropertyChangedEventArgs(in BindingId propertyName) { }

	[Address(RVA = "0x1B37050", Offset = "0x1B37050", Length = "0x10")]
	[Token(Token = "0x6000201")]
	public BindingId get_propertyName() { }

}

