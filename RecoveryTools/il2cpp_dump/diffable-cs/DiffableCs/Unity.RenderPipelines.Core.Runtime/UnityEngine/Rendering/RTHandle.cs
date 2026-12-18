namespace UnityEngine.Rendering;

[Token(Token = "0x2000193")]
public class RTHandle
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007B8")]
	internal RTHandleSystem m_Owner; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007B9")]
	internal RenderTexture m_RT; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007BA")]
	internal Texture m_ExternalTexture; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007BB")]
	internal RenderTargetIdentifier m_NameID; //Field offset: 0x28
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40007BC")]
	internal bool m_EnableMSAA; //Field offset: 0x50
	[FieldOffset(Offset = "0x51")]
	[Token(Token = "0x40007BD")]
	internal bool m_EnableRandomWrite; //Field offset: 0x51
	[FieldOffset(Offset = "0x52")]
	[Token(Token = "0x40007BE")]
	internal bool m_EnableHWDynamicScale; //Field offset: 0x52
	[FieldOffset(Offset = "0x53")]
	[Token(Token = "0x40007BF")]
	internal bool m_RTHasOwnership; //Field offset: 0x53
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40007C0")]
	internal string m_Name; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40007C1")]
	internal bool m_UseCustomHandleScales; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40007C2")]
	internal RTHandleProperties m_CustomHandleProperties; //Field offset: 0x64
	[CompilerGenerated]
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40007C3")]
	private Vector2 <scaleFactor>k__BackingField; //Field offset: 0x94
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40007C4")]
	internal ScaleFunc scaleFunc; //Field offset: 0xA0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40007C5")]
	private bool <useScaling>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40007C6")]
	private Vector2Int <referenceSize>k__BackingField; //Field offset: 0xAC

	[Token(Token = "0x17000161")]
	public Texture externalTexture
	{
		[Address(RVA = "0x193929C", Offset = "0x193929C", Length = "0x8")]
		[Token(Token = "0x6000B24")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000164")]
	public bool isMSAAEnabled
	{
		[Address(RVA = "0x19392C4", Offset = "0x19392C4", Length = "0x8")]
		[Token(Token = "0x6000B27")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000163")]
	public string name
	{
		[Address(RVA = "0x19392BC", Offset = "0x19392BC", Length = "0x8")]
		[Token(Token = "0x6000B26")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000162")]
	public RenderTargetIdentifier nameID
	{
		[Address(RVA = "0x19392A4", Offset = "0x19392A4", Length = "0x18")]
		[Token(Token = "0x6000B25")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700015E")]
	public internal Vector2Int referenceSize
	{
		[Address(RVA = "0x1939248", Offset = "0x1939248", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B20")]
		 get { } //Length: 8
		[Address(RVA = "0x1939250", Offset = "0x1939250", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B21")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000160")]
	public RenderTexture rt
	{
		[Address(RVA = "0x1939294", Offset = "0x1939294", Length = "0x8")]
		[Token(Token = "0x6000B23")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700015F")]
	public RTHandleProperties rtHandleProperties
	{
		[Address(RVA = "0x1939258", Offset = "0x1939258", Length = "0x3C")]
		[Token(Token = "0x6000B22")]
		 get { } //Length: 60
	}

	[Token(Token = "0x1700015C")]
	public internal Vector2 scaleFactor
	{
		[Address(RVA = "0x1939228", Offset = "0x1939228", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B1C")]
		 get { } //Length: 8
		[Address(RVA = "0x1939230", Offset = "0x1939230", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B1D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700015D")]
	public internal bool useScaling
	{
		[Address(RVA = "0x1939238", Offset = "0x1939238", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B1E")]
		 get { } //Length: 8
		[Address(RVA = "0x1939240", Offset = "0x1939240", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B1F")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x19392CC", Offset = "0x19392CC", Length = "0x30")]
	[Token(Token = "0x6000B28")]
	internal RTHandle(RTHandleSystem owner) { }

	[Address(RVA = "0x1939220", Offset = "0x1939220", Length = "0x8")]
	[Token(Token = "0x6000B1B")]
	public void ClearCustomHandleProperties() { }

	[Address(RVA = "0x19399A4", Offset = "0x19399A4", Length = "0x8")]
	[Token(Token = "0x6000B34")]
	public void CopyToFastMemory(CommandBuffer cmd, float residencyFraction = 1, FastMemoryFlags flags = 1) { }

	[Address(RVA = "0x193929C", Offset = "0x193929C", Length = "0x8")]
	[Token(Token = "0x6000B24")]
	public Texture get_externalTexture() { }

	[Address(RVA = "0x19392C4", Offset = "0x19392C4", Length = "0x8")]
	[Token(Token = "0x6000B27")]
	public bool get_isMSAAEnabled() { }

	[Address(RVA = "0x19392BC", Offset = "0x19392BC", Length = "0x8")]
	[Token(Token = "0x6000B26")]
	public string get_name() { }

	[Address(RVA = "0x19392A4", Offset = "0x19392A4", Length = "0x18")]
	[Token(Token = "0x6000B25")]
	public RenderTargetIdentifier get_nameID() { }

	[Address(RVA = "0x1939248", Offset = "0x1939248", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B20")]
	public Vector2Int get_referenceSize() { }

	[Address(RVA = "0x1939294", Offset = "0x1939294", Length = "0x8")]
	[Token(Token = "0x6000B23")]
	public RenderTexture get_rt() { }

	[Address(RVA = "0x1939258", Offset = "0x1939258", Length = "0x3C")]
	[Token(Token = "0x6000B22")]
	public RTHandleProperties get_rtHandleProperties() { }

	[Address(RVA = "0x1939228", Offset = "0x1939228", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B1C")]
	public Vector2 get_scaleFactor() { }

	[Address(RVA = "0x1939238", Offset = "0x1939238", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B1E")]
	public bool get_useScaling() { }

	[Address(RVA = "0x1939420", Offset = "0x1939420", Length = "0xBC")]
	[Token(Token = "0x6000B2F")]
	public int GetInstanceID() { }

	[Address(RVA = "0x1939728", Offset = "0x1939728", Length = "0x1F4")]
	[Token(Token = "0x6000B32")]
	public Vector2Int GetScaledSize() { }

	[Address(RVA = "0x1939534", Offset = "0x1939534", Length = "0x1F4")]
	[Token(Token = "0x6000B31")]
	public Vector2Int GetScaledSize(Vector2Int refSize) { }

	[Address(RVA = "0x1937B20", Offset = "0x1937B20", Length = "0x2C")]
	[Token(Token = "0x6000B29")]
	public static RenderTargetIdentifier op_Implicit(RTHandle handle) { }

	[Address(RVA = "0x19392FC", Offset = "0x19392FC", Length = "0x84")]
	[Token(Token = "0x6000B2A")]
	public static Texture op_Implicit(RTHandle handle) { }

	[Address(RVA = "0x1939380", Offset = "0x1939380", Length = "0xC")]
	[Token(Token = "0x6000B2B")]
	public static RenderTexture op_Implicit(RTHandle handle) { }

	[Address(RVA = "0x193412C", Offset = "0x193412C", Length = "0xB4")]
	[Token(Token = "0x6000B30")]
	public void Release() { }

	[Address(RVA = "0x1939250", Offset = "0x1939250", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B21")]
	internal void set_referenceSize(Vector2Int value) { }

	[Address(RVA = "0x1939230", Offset = "0x1939230", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B1D")]
	internal void set_scaleFactor(Vector2 value) { }

	[Address(RVA = "0x1939240", Offset = "0x1939240", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B1F")]
	internal void set_useScaling(bool value) { }

	[Address(RVA = "0x1939200", Offset = "0x1939200", Length = "0x20")]
	[Token(Token = "0x6000B1A")]
	public void SetCustomHandleProperties(in RTHandleProperties properties) { }

	[Address(RVA = "0x193938C", Offset = "0x193938C", Length = "0x4C")]
	[Token(Token = "0x6000B2C")]
	internal void SetRenderTexture(RenderTexture rt, bool transferOwnership = true) { }

	[Address(RVA = "0x19393D8", Offset = "0x19393D8", Length = "0x48")]
	[Token(Token = "0x6000B2D")]
	internal void SetTexture(Texture tex) { }

	[Address(RVA = "0x19391B4", Offset = "0x19391B4", Length = "0x1C")]
	[Token(Token = "0x6000B2E")]
	internal void SetTexture(RenderTargetIdentifier tex) { }

	[Address(RVA = "0x19399AC", Offset = "0x19399AC", Length = "0x5C")]
	[Token(Token = "0x6000B35")]
	public void SwitchOutFastMemory(CommandBuffer cmd, bool copyContents = true) { }

	[Address(RVA = "0x193991C", Offset = "0x193991C", Length = "0x88")]
	[Token(Token = "0x6000B33")]
	public void SwitchToFastMemory(CommandBuffer cmd, float residencyFraction = 1, FastMemoryFlags flags = 1, bool copyContents = false) { }

}

