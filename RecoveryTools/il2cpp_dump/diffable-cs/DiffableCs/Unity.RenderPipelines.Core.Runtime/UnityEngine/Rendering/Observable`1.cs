namespace UnityEngine.Rendering;

[Token(Token = "0x200005B")]
public struct Observable
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000136")]
	private Action<T> onValueChanged; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000137")]
	private T m_Value; //Field offset: 0x0

	[Token(Token = "0x14000002")]
	public event Action<T> onValueChanged
	{
		[Address(RVA = "0x102B3A4", Offset = "0x102B3A4", Length = "0x120")]
		[CompilerGenerated]
		[Token(Token = "0x60004B6")]
		 add { } //Length: 288
		[Address(RVA = "0x102B4C4", Offset = "0x102B4C4", Length = "0x120")]
		[CompilerGenerated]
		[Token(Token = "0x60004B7")]
		 remove { } //Length: 288
	}

	[Token(Token = "0x1700003F")]
	public T value
	{
		[Address(RVA = "0x102B5E4", Offset = "0x102B5E4", Length = "0x8C")]
		[Token(Token = "0x60004B8")]
		 get { } //Length: 140
		[Address(RVA = "0x102B670", Offset = "0x102B670", Length = "0x350")]
		[Token(Token = "0x60004B9")]
		 set { } //Length: 848
	}

	[Address(RVA = "0x102B9C0", Offset = "0x102B9C0", Length = "0x164")]
	[Token(Token = "0x60004BA")]
	public Observable`1(T newValue) { }

	[Address(RVA = "0x102B3A4", Offset = "0x102B3A4", Length = "0x120")]
	[CompilerGenerated]
	[Token(Token = "0x60004B6")]
	public void add_onValueChanged(Action<T> value) { }

	[Address(RVA = "0x102B5E4", Offset = "0x102B5E4", Length = "0x8C")]
	[Token(Token = "0x60004B8")]
	public T get_value() { }

	[Address(RVA = "0x102B4C4", Offset = "0x102B4C4", Length = "0x120")]
	[CompilerGenerated]
	[Token(Token = "0x60004B7")]
	public void remove_onValueChanged(Action<T> value) { }

	[Address(RVA = "0x102B670", Offset = "0x102B670", Length = "0x350")]
	[Token(Token = "0x60004B9")]
	public void set_value(T value) { }

}

