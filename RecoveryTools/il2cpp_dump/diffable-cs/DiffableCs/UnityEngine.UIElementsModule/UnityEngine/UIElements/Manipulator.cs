namespace UnityEngine.UIElements;

[Token(Token = "0x2000278")]
public abstract class Manipulator : IManipulator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009B7")]
	private VisualElement m_Target; //Field offset: 0x10

	[Token(Token = "0x17000336")]
	public override VisualElement target
	{
		[Address(RVA = "0x1CA1DC4", Offset = "0x1CA1DC4", Length = "0x8")]
		[Token(Token = "0x600113A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA2748", Offset = "0x1CA2748", Length = "0x54")]
		[Token(Token = "0x600113B")]
		 set { } //Length: 84
	}

	[Address(RVA = "0x1CA1BB8", Offset = "0x1CA1BB8", Length = "0x8")]
	[Token(Token = "0x600113C")]
	protected Manipulator() { }

	[Address(RVA = "0x1CA1DC4", Offset = "0x1CA1DC4", Length = "0x8")]
	[Token(Token = "0x600113A")]
	public override VisualElement get_target() { }

	[Token(Token = "0x6001138")]
	protected abstract void RegisterCallbacksOnTarget() { }

	[Address(RVA = "0x1CA2748", Offset = "0x1CA2748", Length = "0x54")]
	[Token(Token = "0x600113B")]
	public override void set_target(VisualElement value) { }

	[Token(Token = "0x6001139")]
	protected abstract void UnregisterCallbacksFromTarget() { }

}

