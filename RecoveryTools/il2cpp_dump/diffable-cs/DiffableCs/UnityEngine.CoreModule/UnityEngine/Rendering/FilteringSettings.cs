namespace UnityEngine.Rendering;

[Token(Token = "0x200031C")]
public struct FilteringSettings : IEquatable<FilteringSettings>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400095E")]
	private RenderQueueRange m_RenderQueueRange; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400095F")]
	private int m_LayerMask; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000960")]
	private uint m_RenderingLayerMask; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000961")]
	private uint m_BatchLayerMask; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000962")]
	private int m_ExcludeMotionVectorObjects; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000963")]
	private int m_ForceAllMotionVectorObjects; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000964")]
	private SortingLayerRange m_SortingLayerRange; //Field offset: 0x1C

	[Token(Token = "0x170002A0")]
	public uint batchLayerMask
	{
		[Address(RVA = "0x1A6427C", Offset = "0x1A6427C", Length = "0x8")]
		[Token(Token = "0x600118A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002A1")]
	public bool excludeMotionVectorObjects
	{
		[Address(RVA = "0x1A64284", Offset = "0x1A64284", Length = "0xC")]
		[Token(Token = "0x600118B")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1A640E4", Offset = "0x1A640E4", Length = "0x188")]
	[Token(Token = "0x6001189")]
	public FilteringSettings(Nullable<RenderQueueRange> renderQueueRange = null, int layerMask = -1, uint renderingLayerMask = 4294967295, int excludeMotionVectorObjects = 0) { }

	[Address(RVA = "0x1A64290", Offset = "0x1A64290", Length = "0xD4")]
	[Token(Token = "0x600118C")]
	public override bool Equals(FilteringSettings other) { }

	[Address(RVA = "0x1A6438C", Offset = "0x1A6438C", Length = "0x88")]
	[Token(Token = "0x600118D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A64414", Offset = "0x1A64414", Length = "0x94")]
	[Token(Token = "0x600118E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A644BC", Offset = "0x1A644BC", Length = "0x28")]
	[Token(Token = "0x600118F")]
	public static bool op_Equality(FilteringSettings left, FilteringSettings right) { }

	[Address(RVA = "0x1A6427C", Offset = "0x1A6427C", Length = "0x8")]
	[Token(Token = "0x600118A")]
	public void set_batchLayerMask(uint value) { }

	[Address(RVA = "0x1A64284", Offset = "0x1A64284", Length = "0xC")]
	[Token(Token = "0x600118B")]
	public void set_excludeMotionVectorObjects(bool value) { }

}

