namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200052C")]
internal struct ConvertMeshJobData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001159")]
	public IntPtr vertSrc; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400115A")]
	public IntPtr vertDst; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400115B")]
	public int vertCount; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400115C")]
	public Matrix4x4 transform; //Field offset: 0x14
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400115D")]
	public Color32 xformClipPages; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400115E")]
	public Color32 ids; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400115F")]
	public Color32 addFlags; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001160")]
	public Color32 opacityPage; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4001161")]
	public Color32 textCoreSettingsPage; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001162")]
	public int usesTextCoreSettings; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4001163")]
	public float textureId; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001164")]
	public int gradientSettingsIndexOffset; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001165")]
	public IntPtr indexSrc; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4001166")]
	public IntPtr indexDst; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4001167")]
	public int indexCount; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4001168")]
	public int indexOffset; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4001169")]
	public int flipIndices; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x400116A")]
	public int forceZ; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400116B")]
	public float positionZ; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x400116C")]
	public int remapUVs; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400116D")]
	public Rect atlasRect; //Field offset: 0xA0

}

