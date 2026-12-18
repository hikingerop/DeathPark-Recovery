namespace UnityEngine.Rendering;

[Token(Token = "0x20001EC")]
public abstract class VolumeParameter : ICloneable
{
	[Token(Token = "0x4000949")]
	public const string k_DebuggerDisplay = "{m_Value} ({m_OverrideState})"; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x400094A")]
	protected bool m_OverrideState; //Field offset: 0x10

	[Token(Token = "0x170001CF")]
	public override bool overrideState
	{
		[Address(RVA = "0x1959828", Offset = "0x1959828", Length = "0x8")]
		[Token(Token = "0x6000E0B")]
		 get { } //Length: 8
		[Address(RVA = "0x1959830", Offset = "0x1959830", Length = "0x8")]
		[Token(Token = "0x6000E0C")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1959844", Offset = "0x1959844", Length = "0x8")]
	[Token(Token = "0x6000E15")]
	protected VolumeParameter() { }

	[Token(Token = "0x6000E14")]
	public abstract object Clone() { }

	[Address(RVA = "0x1959828", Offset = "0x1959828", Length = "0x8")]
	[Token(Token = "0x6000E0B")]
	public override bool get_overrideState() { }

	[Address(RVA = "0xF5FA5C", Offset = "0xF5FA5C", Length = "0x174")]
	[Token(Token = "0x6000E0E")]
	public T GetValue() { }

	[Token(Token = "0x6000E0D")]
	internal abstract void Interp(VolumeParameter from, VolumeParameter to, float t) { }

	[Address(RVA = "0x195937C", Offset = "0x195937C", Length = "0x12C")]
	[Token(Token = "0x6000E12")]
	public static bool IsObjectParameter(Type type) { }

	[Address(RVA = "0x195983C", Offset = "0x195983C", Length = "0x4")]
	[Token(Token = "0x6000E11")]
	protected private override void OnDisable() { }

	[Address(RVA = "0x1959838", Offset = "0x1959838", Length = "0x4")]
	[Token(Token = "0x6000E10")]
	protected private override void OnEnable() { }

	[Address(RVA = "0x1959840", Offset = "0x1959840", Length = "0x4")]
	[Token(Token = "0x6000E13")]
	public override void Release() { }

	[Address(RVA = "0x1959830", Offset = "0x1959830", Length = "0x8")]
	[Token(Token = "0x6000E0C")]
	public override void set_overrideState(bool value) { }

	[Token(Token = "0x6000E0F")]
	public abstract void SetValue(VolumeParameter parameter) { }

}

