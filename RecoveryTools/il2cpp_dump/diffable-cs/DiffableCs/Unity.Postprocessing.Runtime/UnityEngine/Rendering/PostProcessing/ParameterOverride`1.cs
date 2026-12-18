namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000050")]
public class ParameterOverride : ParameterOverride
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000159")]
	public T value; //Field offset: 0x0

	[Address(RVA = "0x102C2DC", Offset = "0x102C2DC", Length = "0xD0")]
	[Token(Token = "0x60000C3")]
	public ParameterOverride`1() { }

	[Address(RVA = "0x102C3AC", Offset = "0x102C3AC", Length = "0xE0")]
	[Token(Token = "0x60000C4")]
	public ParameterOverride`1(T value) { }

	[Address(RVA = "0x102C48C", Offset = "0x102C48C", Length = "0xDC")]
	[Token(Token = "0x60000C5")]
	public ParameterOverride`1(T value, bool overrideState) { }

	[Address(RVA = "0x102C910", Offset = "0x102C910", Length = "0x130")]
	[Token(Token = "0x60000CA")]
	public virtual int GetHash() { }

	[Address(RVA = "0x102C568", Offset = "0x102C568", Length = "0x124")]
	[Token(Token = "0x60000C6")]
	internal virtual void Interp(ParameterOverride from, ParameterOverride to, float t) { }

	[Address(RVA = "0x102C68C", Offset = "0x102C68C", Length = "0x104")]
	[Token(Token = "0x60000C7")]
	public override void Interp(T from, T to, float t) { }

	[Address(RVA = "0x102CA40", Offset = "0x102CA40", Length = "0x88")]
	[Token(Token = "0x60000CB")]
	public static T op_Implicit(ParameterOverride<T> prop) { }

	[Address(RVA = "0x102C790", Offset = "0x102C790", Length = "0xBC")]
	[Token(Token = "0x60000C8")]
	public void Override(T x) { }

	[Address(RVA = "0x102C84C", Offset = "0x102C84C", Length = "0xC4")]
	[Token(Token = "0x60000C9")]
	internal virtual void SetValue(ParameterOverride parameter) { }

}

