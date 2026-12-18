namespace UnityEngine.Rendering;

[Token(Token = "0x200031A")]
public struct DrawingSettings : IEquatable<DrawingSettings>
{
	[CompilerGenerated]
	[Token(Token = "0x200031B")]
	[UnsafeValueType]
	internal struct <shaderPassNames>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400095D")]
		public int FixedElementField; //Field offset: 0x0

	}

	[Token(Token = "0x4000951")]
	public static readonly int maxShaderPasses; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000952")]
	private SortingSettings m_SortingSettings; //Field offset: 0x0
	[FieldOffset(Offset = "0x60")]
	[FixedBuffer(typeof(int), 16)]
	[Token(Token = "0x4000953")]
	internal <shaderPassNames>e__FixedBuffer shaderPassNames; //Field offset: 0x60
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000954")]
	private PerObjectData m_PerObjectData; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000955")]
	private DrawRendererFlags m_Flags; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000956")]
	private int m_OverrideShaderID; //Field offset: 0xA8
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x4000957")]
	private int m_OverrideShaderPassIndex; //Field offset: 0xAC
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000958")]
	private int m_OverrideMaterialInstanceId; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000959")]
	private int m_OverrideMaterialPassIndex; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400095A")]
	private int m_fallbackMaterialInstanceId; //Field offset: 0xB8
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x400095B")]
	private int m_MainLightIndex; //Field offset: 0xBC
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x400095C")]
	private int m_UseSrpBatcher; //Field offset: 0xC0

	[Token(Token = "0x1700029C")]
	public Material overrideMaterial
	{
		[Address(RVA = "0x1A638C0", Offset = "0x1A638C0", Length = "0x2C")]
		[Token(Token = "0x600117E")]
		 set { } //Length: 44
	}

	[Token(Token = "0x1700029E")]
	public int overrideMaterialPassIndex
	{
		[Address(RVA = "0x1A63918", Offset = "0x1A63918", Length = "0x8")]
		[Token(Token = "0x6001180")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700029D")]
	public Shader overrideShader
	{
		[Address(RVA = "0x1A638EC", Offset = "0x1A638EC", Length = "0x2C")]
		[Token(Token = "0x600117F")]
		 set { } //Length: 44
	}

	[Token(Token = "0x1700029F")]
	public int overrideShaderPassIndex
	{
		[Address(RVA = "0x1A63920", Offset = "0x1A63920", Length = "0x8")]
		[Token(Token = "0x6001181")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700029B")]
	public PerObjectData perObjectData
	{
		[Address(RVA = "0x1A638B8", Offset = "0x1A638B8", Length = "0x8")]
		[Token(Token = "0x600117D")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A64098", Offset = "0x1A64098", Length = "0x4C")]
	[Token(Token = "0x6001188")]
	private static DrawingSettings() { }

	[Address(RVA = "0x1A637EC", Offset = "0x1A637EC", Length = "0xC4")]
	[Token(Token = "0x600117C")]
	public DrawingSettings(ShaderTagId shaderPassName, SortingSettings sortingSettings) { }

	[Address(RVA = "0x1A63BB4", Offset = "0x1A63BB4", Length = "0x13C")]
	[Token(Token = "0x6001184")]
	public override bool Equals(DrawingSettings other) { }

	[Address(RVA = "0x1A63DCC", Offset = "0x1A63DCC", Length = "0xFC")]
	[Token(Token = "0x6001185")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A63EC8", Offset = "0x1A63EC8", Length = "0x58")]
	[Token(Token = "0x6001186")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A63928", Offset = "0x1A63928", Length = "0x13C")]
	[Token(Token = "0x6001182")]
	public ShaderTagId GetShaderPassName(int index) { }

	[Address(RVA = "0x1A63FDC", Offset = "0x1A63FDC", Length = "0xBC")]
	[Token(Token = "0x6001187")]
	public static bool op_Equality(DrawingSettings left, DrawingSettings right) { }

	[Address(RVA = "0x1A638C0", Offset = "0x1A638C0", Length = "0x2C")]
	[Token(Token = "0x600117E")]
	public void set_overrideMaterial(Material value) { }

	[Address(RVA = "0x1A63918", Offset = "0x1A63918", Length = "0x8")]
	[Token(Token = "0x6001180")]
	public void set_overrideMaterialPassIndex(int value) { }

	[Address(RVA = "0x1A638EC", Offset = "0x1A638EC", Length = "0x2C")]
	[Token(Token = "0x600117F")]
	public void set_overrideShader(Shader value) { }

	[Address(RVA = "0x1A63920", Offset = "0x1A63920", Length = "0x8")]
	[Token(Token = "0x6001181")]
	public void set_overrideShaderPassIndex(int value) { }

	[Address(RVA = "0x1A638B8", Offset = "0x1A638B8", Length = "0x8")]
	[Token(Token = "0x600117D")]
	public void set_perObjectData(PerObjectData value) { }

	[Address(RVA = "0x1A63A6C", Offset = "0x1A63A6C", Length = "0x148")]
	[Token(Token = "0x6001183")]
	public void SetShaderPassName(int index, ShaderTagId shaderPassName) { }

}

