namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200004F")]
public abstract class ParameterOverride
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000158")]
	public bool overrideState; //Field offset: 0x10

	[Address(RVA = "0x17BFAAC", Offset = "0x17BFAAC", Length = "0x8")]
	[Token(Token = "0x60000C2")]
	protected ParameterOverride() { }

	[Token(Token = "0x60000BD")]
	public abstract int GetHash() { }

	[Address(RVA = "0xF432C4", Offset = "0xF432C4", Length = "0xB0")]
	[Token(Token = "0x60000BE")]
	public T GetValue() { }

	[Token(Token = "0x60000BC")]
	internal abstract void Interp(ParameterOverride from, ParameterOverride to, float t) { }

	[Address(RVA = "0x17BFAA8", Offset = "0x17BFAA8", Length = "0x4")]
	[Token(Token = "0x60000C0")]
	protected private override void OnDisable() { }

	[Address(RVA = "0x17BFAA4", Offset = "0x17BFAA4", Length = "0x4")]
	[Token(Token = "0x60000BF")]
	protected private override void OnEnable() { }

	[Token(Token = "0x60000C1")]
	internal abstract void SetValue(ParameterOverride parameter) { }

}

