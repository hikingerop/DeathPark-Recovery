namespace UnityEngine.UIElements;

[Token(Token = "0x2000254")]
public class DynamicAtlasSettings
{
	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000913")]
	private int m_MinAtlasSize; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000914")]
	private int m_MaxAtlasSize; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000915")]
	private int m_MaxSubTextureSize; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000916")]
	private DynamicAtlasFilters m_ActiveFilters; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000917")]
	private DynamicAtlasCustomFilter m_CustomFilter; //Field offset: 0x20

	[Token(Token = "0x170002FB")]
	public DynamicAtlasFilters activeFilters
	{
		[Address(RVA = "0x1C96FA8", Offset = "0x1C96FA8", Length = "0x8")]
		[Token(Token = "0x6001041")]
		 get { } //Length: 8
		[Address(RVA = "0x1C96FB0", Offset = "0x1C96FB0", Length = "0x8")]
		[Token(Token = "0x6001042")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002FD")]
	public DynamicAtlasCustomFilter customFilter
	{
		[Address(RVA = "0x1C96FC0", Offset = "0x1C96FC0", Length = "0x8")]
		[Token(Token = "0x6001044")]
		 get { } //Length: 8
		[Address(RVA = "0x1C96FC8", Offset = "0x1C96FC8", Length = "0x8")]
		[Token(Token = "0x6001045")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002FC")]
	public static DynamicAtlasFilters defaultFilters
	{
		[Address(RVA = "0x1C96FB8", Offset = "0x1C96FB8", Length = "0x8")]
		[Token(Token = "0x6001043")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002FE")]
	public static DynamicAtlasSettings defaults
	{
		[Address(RVA = "0x1C96FD0", Offset = "0x1C96FD0", Length = "0x84")]
		[Token(Token = "0x6001046")]
		 get { } //Length: 132
	}

	[Token(Token = "0x170002F9")]
	public int maxAtlasSize
	{
		[Address(RVA = "0x1C96F88", Offset = "0x1C96F88", Length = "0x8")]
		[Token(Token = "0x600103D")]
		 get { } //Length: 8
		[Address(RVA = "0x1C96F90", Offset = "0x1C96F90", Length = "0x8")]
		[Token(Token = "0x600103E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002FA")]
	public int maxSubTextureSize
	{
		[Address(RVA = "0x1C96F98", Offset = "0x1C96F98", Length = "0x8")]
		[Token(Token = "0x600103F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C96FA0", Offset = "0x1C96FA0", Length = "0x8")]
		[Token(Token = "0x6001040")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002F8")]
	public int minAtlasSize
	{
		[Address(RVA = "0x1C96F78", Offset = "0x1C96F78", Length = "0x8")]
		[Token(Token = "0x600103B")]
		 get { } //Length: 8
		[Address(RVA = "0x1C96F80", Offset = "0x1C96F80", Length = "0x8")]
		[Token(Token = "0x600103C")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1C97054", Offset = "0x1C97054", Length = "0x8")]
	[Token(Token = "0x6001047")]
	public DynamicAtlasSettings() { }

	[Address(RVA = "0x1C96FA8", Offset = "0x1C96FA8", Length = "0x8")]
	[Token(Token = "0x6001041")]
	public DynamicAtlasFilters get_activeFilters() { }

	[Address(RVA = "0x1C96FC0", Offset = "0x1C96FC0", Length = "0x8")]
	[Token(Token = "0x6001044")]
	public DynamicAtlasCustomFilter get_customFilter() { }

	[Address(RVA = "0x1C96FB8", Offset = "0x1C96FB8", Length = "0x8")]
	[Token(Token = "0x6001043")]
	public static DynamicAtlasFilters get_defaultFilters() { }

	[Address(RVA = "0x1C96FD0", Offset = "0x1C96FD0", Length = "0x84")]
	[Token(Token = "0x6001046")]
	public static DynamicAtlasSettings get_defaults() { }

	[Address(RVA = "0x1C96F88", Offset = "0x1C96F88", Length = "0x8")]
	[Token(Token = "0x600103D")]
	public int get_maxAtlasSize() { }

	[Address(RVA = "0x1C96F98", Offset = "0x1C96F98", Length = "0x8")]
	[Token(Token = "0x600103F")]
	public int get_maxSubTextureSize() { }

	[Address(RVA = "0x1C96F78", Offset = "0x1C96F78", Length = "0x8")]
	[Token(Token = "0x600103B")]
	public int get_minAtlasSize() { }

	[Address(RVA = "0x1C96FB0", Offset = "0x1C96FB0", Length = "0x8")]
	[Token(Token = "0x6001042")]
	public void set_activeFilters(DynamicAtlasFilters value) { }

	[Address(RVA = "0x1C96FC8", Offset = "0x1C96FC8", Length = "0x8")]
	[Token(Token = "0x6001045")]
	public void set_customFilter(DynamicAtlasCustomFilter value) { }

	[Address(RVA = "0x1C96F90", Offset = "0x1C96F90", Length = "0x8")]
	[Token(Token = "0x600103E")]
	public void set_maxAtlasSize(int value) { }

	[Address(RVA = "0x1C96FA0", Offset = "0x1C96FA0", Length = "0x8")]
	[Token(Token = "0x6001040")]
	public void set_maxSubTextureSize(int value) { }

	[Address(RVA = "0x1C96F80", Offset = "0x1C96F80", Length = "0x8")]
	[Token(Token = "0x600103C")]
	public void set_minAtlasSize(int value) { }

}

