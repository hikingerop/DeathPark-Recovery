namespace UnityEngine.ProBuilder;

[Token(Token = "0x200000A")]
public struct AutoUnwrapSettings
{
	[Token(Token = "0x200000B")]
	internal enum Anchor
	{
		UpperLeft = 0,
		UpperCenter = 1,
		UpperRight = 2,
		MiddleLeft = 3,
		MiddleCenter = 4,
		MiddleRight = 5,
		LowerLeft = 6,
		LowerCenter = 7,
		LowerRight = 8,
		None = 9,
	}

	[Token(Token = "0x200000C")]
	internal enum Fill
	{
		Fit = 0,
		Tile = 1,
		Stretch = 2,
	}

	[FieldOffset(Offset = "0x0")]
	[FormerlySerializedAs("useWorldSpace")]
	[SerializeField]
	[Token(Token = "0x4000013")]
	private bool m_UseWorldSpace; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[FormerlySerializedAs("flipU")]
	[SerializeField]
	[Token(Token = "0x4000014")]
	private bool m_FlipU; //Field offset: 0x1
	[FieldOffset(Offset = "0x2")]
	[FormerlySerializedAs("flipV")]
	[SerializeField]
	[Token(Token = "0x4000015")]
	private bool m_FlipV; //Field offset: 0x2
	[FieldOffset(Offset = "0x3")]
	[FormerlySerializedAs("swapUV")]
	[SerializeField]
	[Token(Token = "0x4000016")]
	private bool m_SwapUV; //Field offset: 0x3
	[FieldOffset(Offset = "0x4")]
	[FormerlySerializedAs("fill")]
	[SerializeField]
	[Token(Token = "0x4000017")]
	private Fill m_Fill; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[FormerlySerializedAs("scale")]
	[SerializeField]
	[Token(Token = "0x4000018")]
	private Vector2 m_Scale; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("offset")]
	[SerializeField]
	[Token(Token = "0x4000019")]
	private Vector2 m_Offset; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[FormerlySerializedAs("rotation")]
	[SerializeField]
	[Token(Token = "0x400001A")]
	private float m_Rotation; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[FormerlySerializedAs("anchor")]
	[SerializeField]
	[Token(Token = "0x400001B")]
	private Anchor m_Anchor; //Field offset: 0x1C

	[Token(Token = "0x1700000F")]
	public Anchor anchor
	{
		[Address(RVA = "0x17F0850", Offset = "0x17F0850", Length = "0x8")]
		[Token(Token = "0x600003F")]
		 get { } //Length: 8
		[Address(RVA = "0x17F0858", Offset = "0x17F0858", Length = "0x8")]
		[Token(Token = "0x6000040")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	public static AutoUnwrapSettings defaultAutoUnwrapSettings
	{
		[Address(RVA = "0x17F07A0", Offset = "0x17F07A0", Length = "0x18")]
		[Token(Token = "0x600002E")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700000B")]
	public Fill fill
	{
		[Address(RVA = "0x17F0810", Offset = "0x17F0810", Length = "0x8")]
		[Token(Token = "0x6000037")]
		 get { } //Length: 8
		[Address(RVA = "0x17F0818", Offset = "0x17F0818", Length = "0x8")]
		[Token(Token = "0x6000038")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public static AutoUnwrapSettings fit
	{
		[Address(RVA = "0x17F08D4", Offset = "0x17F08D4", Length = "0x18")]
		[Token(Token = "0x6000043")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000008")]
	public bool flipU
	{
		[Address(RVA = "0x17F07E0", Offset = "0x17F07E0", Length = "0x8")]
		[Token(Token = "0x6000031")]
		 get { } //Length: 8
		[Address(RVA = "0x17F07E8", Offset = "0x17F07E8", Length = "0x8")]
		[Token(Token = "0x6000032")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public bool flipV
	{
		[Address(RVA = "0x17F07F0", Offset = "0x17F07F0", Length = "0x8")]
		[Token(Token = "0x6000033")]
		 get { } //Length: 8
		[Address(RVA = "0x17F07F8", Offset = "0x17F07F8", Length = "0x8")]
		[Token(Token = "0x6000034")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public Vector2 offset
	{
		[Address(RVA = "0x17F0830", Offset = "0x17F0830", Length = "0x8")]
		[Token(Token = "0x600003B")]
		 get { } //Length: 8
		[Address(RVA = "0x17F0838", Offset = "0x17F0838", Length = "0x8")]
		[Token(Token = "0x600003C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public float rotation
	{
		[Address(RVA = "0x17F0840", Offset = "0x17F0840", Length = "0x8")]
		[Token(Token = "0x600003D")]
		 get { } //Length: 8
		[Address(RVA = "0x17F0848", Offset = "0x17F0848", Length = "0x8")]
		[Token(Token = "0x600003E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public Vector2 scale
	{
		[Address(RVA = "0x17F0820", Offset = "0x17F0820", Length = "0x8")]
		[Token(Token = "0x6000039")]
		 get { } //Length: 8
		[Address(RVA = "0x17F0828", Offset = "0x17F0828", Length = "0x8")]
		[Token(Token = "0x600003A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public static AutoUnwrapSettings stretch
	{
		[Address(RVA = "0x17F08EC", Offset = "0x17F08EC", Length = "0x18")]
		[Token(Token = "0x6000044")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700000A")]
	public bool swapUV
	{
		[Address(RVA = "0x17F0800", Offset = "0x17F0800", Length = "0x8")]
		[Token(Token = "0x6000035")]
		 get { } //Length: 8
		[Address(RVA = "0x17F0808", Offset = "0x17F0808", Length = "0x8")]
		[Token(Token = "0x6000036")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public static AutoUnwrapSettings tile
	{
		[Address(RVA = "0x17F08BC", Offset = "0x17F08BC", Length = "0x18")]
		[Token(Token = "0x6000042")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000007")]
	public bool useWorldSpace
	{
		[Address(RVA = "0x17F07D0", Offset = "0x17F07D0", Length = "0x8")]
		[Token(Token = "0x600002F")]
		 get { } //Length: 8
		[Address(RVA = "0x17F07D8", Offset = "0x17F07D8", Length = "0x8")]
		[Token(Token = "0x6000030")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17F0860", Offset = "0x17F0860", Length = "0x5C")]
	[Token(Token = "0x6000041")]
	public AutoUnwrapSettings(AutoUnwrapSettings unwrapSettings) { }

	[Address(RVA = "0x17F0850", Offset = "0x17F0850", Length = "0x8")]
	[Token(Token = "0x600003F")]
	public Anchor get_anchor() { }

	[Address(RVA = "0x17F07A0", Offset = "0x17F07A0", Length = "0x18")]
	[Token(Token = "0x600002E")]
	public static AutoUnwrapSettings get_defaultAutoUnwrapSettings() { }

	[Address(RVA = "0x17F0810", Offset = "0x17F0810", Length = "0x8")]
	[Token(Token = "0x6000037")]
	public Fill get_fill() { }

	[Address(RVA = "0x17F08D4", Offset = "0x17F08D4", Length = "0x18")]
	[Token(Token = "0x6000043")]
	public static AutoUnwrapSettings get_fit() { }

	[Address(RVA = "0x17F07E0", Offset = "0x17F07E0", Length = "0x8")]
	[Token(Token = "0x6000031")]
	public bool get_flipU() { }

	[Address(RVA = "0x17F07F0", Offset = "0x17F07F0", Length = "0x8")]
	[Token(Token = "0x6000033")]
	public bool get_flipV() { }

	[Address(RVA = "0x17F0830", Offset = "0x17F0830", Length = "0x8")]
	[Token(Token = "0x600003B")]
	public Vector2 get_offset() { }

	[Address(RVA = "0x17F0840", Offset = "0x17F0840", Length = "0x8")]
	[Token(Token = "0x600003D")]
	public float get_rotation() { }

	[Address(RVA = "0x17F0820", Offset = "0x17F0820", Length = "0x8")]
	[Token(Token = "0x6000039")]
	public Vector2 get_scale() { }

	[Address(RVA = "0x17F08EC", Offset = "0x17F08EC", Length = "0x18")]
	[Token(Token = "0x6000044")]
	public static AutoUnwrapSettings get_stretch() { }

	[Address(RVA = "0x17F0800", Offset = "0x17F0800", Length = "0x8")]
	[Token(Token = "0x6000035")]
	public bool get_swapUV() { }

	[Address(RVA = "0x17F08BC", Offset = "0x17F08BC", Length = "0x18")]
	[Token(Token = "0x6000042")]
	public static AutoUnwrapSettings get_tile() { }

	[Address(RVA = "0x17F07D0", Offset = "0x17F07D0", Length = "0x8")]
	[Token(Token = "0x600002F")]
	public bool get_useWorldSpace() { }

	[Address(RVA = "0x17F07B8", Offset = "0x17F07B8", Length = "0x18")]
	[Token(Token = "0x6000045")]
	public void Reset() { }

	[Address(RVA = "0x17F0858", Offset = "0x17F0858", Length = "0x8")]
	[Token(Token = "0x6000040")]
	public void set_anchor(Anchor value) { }

	[Address(RVA = "0x17F0818", Offset = "0x17F0818", Length = "0x8")]
	[Token(Token = "0x6000038")]
	public void set_fill(Fill value) { }

	[Address(RVA = "0x17F07E8", Offset = "0x17F07E8", Length = "0x8")]
	[Token(Token = "0x6000032")]
	public void set_flipU(bool value) { }

	[Address(RVA = "0x17F07F8", Offset = "0x17F07F8", Length = "0x8")]
	[Token(Token = "0x6000034")]
	public void set_flipV(bool value) { }

	[Address(RVA = "0x17F0838", Offset = "0x17F0838", Length = "0x8")]
	[Token(Token = "0x600003C")]
	public void set_offset(Vector2 value) { }

	[Address(RVA = "0x17F0848", Offset = "0x17F0848", Length = "0x8")]
	[Token(Token = "0x600003E")]
	public void set_rotation(float value) { }

	[Address(RVA = "0x17F0828", Offset = "0x17F0828", Length = "0x8")]
	[Token(Token = "0x600003A")]
	public void set_scale(Vector2 value) { }

	[Address(RVA = "0x17F0808", Offset = "0x17F0808", Length = "0x8")]
	[Token(Token = "0x6000036")]
	public void set_swapUV(bool value) { }

	[Address(RVA = "0x17F07D8", Offset = "0x17F07D8", Length = "0x8")]
	[Token(Token = "0x6000030")]
	public void set_useWorldSpace(bool value) { }

	[Address(RVA = "0x17F0904", Offset = "0x17F0904", Length = "0x36C")]
	[Token(Token = "0x6000046")]
	public virtual string ToString() { }

}

