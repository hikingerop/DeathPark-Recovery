namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001ED")]
public class VolumeParameter : VolumeParameter, IEquatable<VolumeParameter`1<T>>
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x400094B")]
	protected T m_Value; //Field offset: 0x0

	[Token(Token = "0x170001D0")]
	public override T value
	{
		[Address(RVA = "0x10C4C6C", Offset = "0x10C4C6C", Length = "0x3C")]
		[Token(Token = "0x6000E16")]
		 get { } //Length: 60
		[Address(RVA = "0x10C4CA8", Offset = "0x10C4CA8", Length = "0xB0")]
		[Token(Token = "0x6000E17")]
		 set { } //Length: 176
	}

	[Address(RVA = "0x10C4D58", Offset = "0x10C4D58", Length = "0xD0")]
	[Token(Token = "0x6000E18")]
	public VolumeParameter`1() { }

	[Address(RVA = "0x10C4E28", Offset = "0x10C4E28", Length = "0x104")]
	[Token(Token = "0x6000E19")]
	protected VolumeParameter`1(T value, bool overrideState = false) { }

	[Address(RVA = "0x10C5E88", Offset = "0x10C5E88", Length = "0x13C")]
	[Token(Token = "0x6000E24")]
	public virtual object Clone() { }

	[Address(RVA = "0x10C5C0C", Offset = "0x10C5C0C", Length = "0x16C")]
	[Token(Token = "0x6000E22")]
	public override bool Equals(VolumeParameter<T> other) { }

	[Address(RVA = "0x10C5D78", Offset = "0x10C5D78", Length = "0x110")]
	[Token(Token = "0x6000E23")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x10C4C6C", Offset = "0x10C4C6C", Length = "0x3C")]
	[Token(Token = "0x6000E16")]
	public override T get_value() { }

	[Address(RVA = "0x10C5470", Offset = "0x10C5470", Length = "0x270")]
	[Token(Token = "0x6000E1E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x10C4F2C", Offset = "0x10C4F2C", Length = "0x230")]
	[Token(Token = "0x6000E1A")]
	internal virtual void Interp(VolumeParameter from, VolumeParameter to, float t) { }

	[Address(RVA = "0x10C515C", Offset = "0x10C515C", Length = "0x104")]
	[Token(Token = "0x6000E1B")]
	public override void Interp(T from, T to, float t) { }

	[Address(RVA = "0x10C5800", Offset = "0x10C5800", Length = "0x2A0")]
	[Token(Token = "0x6000E20")]
	public static bool op_Equality(VolumeParameter<T> lhs, T rhs) { }

	[Address(RVA = "0x10C5FC4", Offset = "0x10C5FC4", Length = "0x88")]
	[Token(Token = "0x6000E25")]
	public static T op_Explicit(VolumeParameter<T> prop) { }

	[Address(RVA = "0x10C5AA0", Offset = "0x10C5AA0", Length = "0x16C")]
	[Token(Token = "0x6000E21")]
	public static bool op_Inequality(VolumeParameter<T> lhs, T rhs) { }

	[Address(RVA = "0x10C5260", Offset = "0x10C5260", Length = "0xEC")]
	[Token(Token = "0x6000E1C")]
	public void Override(T x) { }

	[Address(RVA = "0x10C4CA8", Offset = "0x10C4CA8", Length = "0xB0")]
	[Token(Token = "0x6000E17")]
	public override void set_value(T value) { }

	[Address(RVA = "0x10C534C", Offset = "0x10C534C", Length = "0x124")]
	[Token(Token = "0x6000E1D")]
	public virtual void SetValue(VolumeParameter parameter) { }

	[Address(RVA = "0x10C56E0", Offset = "0x10C56E0", Length = "0x120")]
	[Token(Token = "0x6000E1F")]
	public virtual string ToString() { }

}

