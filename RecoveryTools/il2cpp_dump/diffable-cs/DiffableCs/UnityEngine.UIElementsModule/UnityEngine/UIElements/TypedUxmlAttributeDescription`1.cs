namespace UnityEngine.UIElements;

[Token(Token = "0x2000492")]
public abstract class TypedUxmlAttributeDescription : UxmlAttributeDescription
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F40")]
	private T <defaultValue>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000924")]
	public T defaultValue
	{
		[Address(RVA = "0x107C3C4", Offset = "0x107C3C4", Length = "0x3C")]
		[CompilerGenerated]
		[Token(Token = "0x6002254")]
		 get { } //Length: 60
		[Address(RVA = "0x107C400", Offset = "0x107C400", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6002255")]
		 set { } //Length: 176
	}

	[Address(RVA = "0x107C4B0", Offset = "0x107C4B0", Length = "0x8")]
	[Token(Token = "0x6002256")]
	protected TypedUxmlAttributeDescription`1() { }

	[Address(RVA = "0x107C3C4", Offset = "0x107C3C4", Length = "0x3C")]
	[CompilerGenerated]
	[Token(Token = "0x6002254")]
	public T get_defaultValue() { }

	[Token(Token = "0x6002253")]
	public abstract T GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0x107C400", Offset = "0x107C400", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6002255")]
	public void set_defaultValue(T value) { }

}

