namespace UnityEngine.AI;

[NativeHeader("Modules/AI/Public/NavMeshBindingTypes.h")]
[Token(Token = "0x200000E")]
public struct NavMeshBuildMarkup
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001C")]
	private int m_OverrideArea; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400001D")]
	private int m_Area; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400001E")]
	private int m_InheritIgnoreFromBuild; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400001F")]
	private int m_IgnoreFromBuild; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000020")]
	private int m_OverrideGenerateLinks; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000021")]
	private int m_GenerateLinks; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000022")]
	private int m_InstanceID; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000023")]
	private int m_IgnoreChildren; //Field offset: 0x1C

	[Token(Token = "0x1700001E")]
	public bool applyToChildren
	{
		[Address(RVA = "0x19CD2B4", Offset = "0x19CD2B4", Length = "0x10")]
		[Token(Token = "0x600005F")]
		 set { } //Length: 16
	}

	[Token(Token = "0x1700001A")]
	public int area
	{
		[Address(RVA = "0x19CD288", Offset = "0x19CD288", Length = "0x8")]
		[Token(Token = "0x600005B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public bool generateLinks
	{
		[Address(RVA = "0x19CD2A8", Offset = "0x19CD2A8", Length = "0xC")]
		[Token(Token = "0x600005E")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700001B")]
	public bool ignoreFromBuild
	{
		[Address(RVA = "0x19CD290", Offset = "0x19CD290", Length = "0xC")]
		[Token(Token = "0x600005C")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000019")]
	public bool overrideArea
	{
		[Address(RVA = "0x19CD27C", Offset = "0x19CD27C", Length = "0xC")]
		[Token(Token = "0x600005A")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700001C")]
	public bool overrideGenerateLinks
	{
		[Address(RVA = "0x19CD29C", Offset = "0x19CD29C", Length = "0xC")]
		[Token(Token = "0x600005D")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700001F")]
	public Transform root
	{
		[Address(RVA = "0x19CD2C4", Offset = "0x19CD2C4", Length = "0x90")]
		[Token(Token = "0x6000060")]
		 set { } //Length: 144
	}

	[Address(RVA = "0x19CD2B4", Offset = "0x19CD2B4", Length = "0x10")]
	[Token(Token = "0x600005F")]
	public void set_applyToChildren(bool value) { }

	[Address(RVA = "0x19CD288", Offset = "0x19CD288", Length = "0x8")]
	[Token(Token = "0x600005B")]
	public void set_area(int value) { }

	[Address(RVA = "0x19CD2A8", Offset = "0x19CD2A8", Length = "0xC")]
	[Token(Token = "0x600005E")]
	public void set_generateLinks(bool value) { }

	[Address(RVA = "0x19CD290", Offset = "0x19CD290", Length = "0xC")]
	[Token(Token = "0x600005C")]
	public void set_ignoreFromBuild(bool value) { }

	[Address(RVA = "0x19CD27C", Offset = "0x19CD27C", Length = "0xC")]
	[Token(Token = "0x600005A")]
	public void set_overrideArea(bool value) { }

	[Address(RVA = "0x19CD29C", Offset = "0x19CD29C", Length = "0xC")]
	[Token(Token = "0x600005D")]
	public void set_overrideGenerateLinks(bool value) { }

	[Address(RVA = "0x19CD2C4", Offset = "0x19CD2C4", Length = "0x90")]
	[Token(Token = "0x6000060")]
	public void set_root(Transform value) { }

}

