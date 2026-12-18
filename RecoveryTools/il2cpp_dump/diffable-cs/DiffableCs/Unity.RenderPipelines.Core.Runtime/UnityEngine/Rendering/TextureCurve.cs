namespace UnityEngine.Rendering;

[DefaultMember("Item")]
[Token(Token = "0x20001DC")]
public class TextureCurve : IDisposable
{
	[Token(Token = "0x4000920")]
	private const int k_Precision = 128; //Field offset: 0x0
	[Token(Token = "0x4000921")]
	private const float k_Step = 0.0078125; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000922")]
	private int <length>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	[Token(Token = "0x4000923")]
	private bool m_Loop; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000924")]
	private float m_ZeroValue; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x4000925")]
	private float m_Range; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000926")]
	private AnimationCurve m_Curve; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000927")]
	private AnimationCurve m_LoopingCurve; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000928")]
	private Texture2D m_Texture; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000929")]
	private bool m_IsCurveDirty; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x400092A")]
	private bool m_IsTextureDirty; //Field offset: 0x39

	[Token(Token = "0x170001C1")]
	public Keyframe Item
	{
		[Address(RVA = "0x19548D0", Offset = "0x19548D0", Length = "0x40")]
		[Token(Token = "0x6000DAF")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001C0")]
	public private int length
	{
		[Address(RVA = "0x19548C0", Offset = "0x19548C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DAD")]
		 get { } //Length: 8
		[Address(RVA = "0x19548C8", Offset = "0x19548C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DAE")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1954910", Offset = "0x1954910", Length = "0x54")]
	[Token(Token = "0x6000DB0")]
	public TextureCurve(AnimationCurve baseCurve, float zeroValue, bool loop, in Vector2 bounds) { }

	[Address(RVA = "0x1954964", Offset = "0x1954964", Length = "0x100")]
	[Token(Token = "0x6000DB1")]
	public TextureCurve(Keyframe[] keys, float zeroValue, bool loop, in Vector2 bounds) { }

	[Address(RVA = "0x1954F5C", Offset = "0x1954F5C", Length = "0x38")]
	[Token(Token = "0x6000DB8")]
	public int AddKey(float time, float value) { }

	[Address(RVA = "0x1954A64", Offset = "0x1954A64", Length = "0x4")]
	[Token(Token = "0x6000DB2")]
	public override void Dispose() { }

	[Address(RVA = "0x1954D40", Offset = "0x1954D40", Length = "0x21C")]
	[Token(Token = "0x6000DB7")]
	public float Evaluate(float time) { }

	[Address(RVA = "0x19548D0", Offset = "0x19548D0", Length = "0x40")]
	[Token(Token = "0x6000DAF")]
	public Keyframe get_Item(int index) { }

	[Address(RVA = "0x19548C0", Offset = "0x19548C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DAD")]
	public int get_length() { }

	[Address(RVA = "0x1954B5C", Offset = "0x1954B5C", Length = "0x1E4")]
	[Token(Token = "0x6000DB6")]
	public Texture2D GetTexture() { }

	[Address(RVA = "0x1954B14", Offset = "0x1954B14", Length = "0x48")]
	[Token(Token = "0x6000DB5")]
	private static GraphicsFormat GetTextureFormat() { }

	[Address(RVA = "0x1954F94", Offset = "0x1954F94", Length = "0x48")]
	[Token(Token = "0x6000DB9")]
	public int MoveKey(int index, in Keyframe key) { }

	[Address(RVA = "0x1954A68", Offset = "0x1954A68", Length = "0xA0")]
	[Token(Token = "0x6000DB3")]
	public void Release() { }

	[Address(RVA = "0x1954FDC", Offset = "0x1954FDC", Length = "0x2C")]
	[Token(Token = "0x6000DBA")]
	public void RemoveKey(int index) { }

	[Address(RVA = "0x19548C8", Offset = "0x19548C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DAE")]
	private void set_length(int value) { }

	[Address(RVA = "0x1954B08", Offset = "0x1954B08", Length = "0xC")]
	[Token(Token = "0x6000DB4")]
	public void SetDirty() { }

	[Address(RVA = "0x1955008", Offset = "0x1955008", Length = "0x2C")]
	[Token(Token = "0x6000DBB")]
	public void SmoothTangents(int index, float weight) { }

}

