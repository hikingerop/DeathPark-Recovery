namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002A7")]
public class DebugUIHandlerEnumField : DebugUIHandlerField<EnumField>
{

	[Address(RVA = "0x19911A4", Offset = "0x19911A4", Length = "0x48")]
	[Token(Token = "0x6001257")]
	public DebugUIHandlerEnumField() { }

	[Address(RVA = "0x1990F6C", Offset = "0x1990F6C", Length = "0x1A0")]
	[Token(Token = "0x6001255")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x1990DF8", Offset = "0x1990DF8", Length = "0x174")]
	[Token(Token = "0x6001254")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x199110C", Offset = "0x199110C", Length = "0x98")]
	[Token(Token = "0x6001256")]
	public virtual void UpdateValueLabel() { }

}

