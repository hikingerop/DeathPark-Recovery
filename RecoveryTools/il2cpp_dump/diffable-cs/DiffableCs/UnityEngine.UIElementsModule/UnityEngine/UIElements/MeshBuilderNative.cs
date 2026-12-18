namespace UnityEngine.UIElements;

[NativeHeader("Modules/UIElements/Core/Native/Renderer/UIRMeshBuilder.bindings.h")]
[Token(Token = "0x200027E")]
internal static class MeshBuilderNative
{
	[Token(Token = "0x2000280")]
	internal struct NativeBorderParams
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009C3")]
		public Rect rect; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009C4")]
		public Color leftColor; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009C5")]
		public Color topColor; //Field offset: 0x20
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009C6")]
		public Color rightColor; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40009C7")]
		public Color bottomColor; //Field offset: 0x40
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40009C8")]
		public float leftWidth; //Field offset: 0x50
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40009C9")]
		public float topWidth; //Field offset: 0x54
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40009CA")]
		public float rightWidth; //Field offset: 0x58
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40009CB")]
		public float bottomWidth; //Field offset: 0x5C
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40009CC")]
		public Vector2 topLeftRadius; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40009CD")]
		public Vector2 topRightRadius; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40009CE")]
		public Vector2 bottomRightRadius; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40009CF")]
		public Vector2 bottomLeftRadius; //Field offset: 0x78
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40009D0")]
		internal NativeColorPage leftColorPage; //Field offset: 0x80
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40009D1")]
		internal NativeColorPage topColorPage; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40009D2")]
		internal NativeColorPage rightColorPage; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40009D3")]
		internal NativeColorPage bottomColorPage; //Field offset: 0x98

	}

	[Token(Token = "0x200027F")]
	internal struct NativeColorPage
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009C1")]
		public int isValid; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40009C2")]
		public Color32 pageAndID; //Field offset: 0x4

	}

	[Token(Token = "0x2000281")]
	internal struct NativeRectParams
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009D4")]
		public Rect rect; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009D5")]
		public Rect subRect; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009D6")]
		public Rect uv; //Field offset: 0x20
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009D7")]
		public Color color; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40009D8")]
		public ScaleMode scaleMode; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40009D9")]
		public IntPtr backgroundRepeatInstanceList; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40009DA")]
		public int backgroundRepeatInstanceListStartIndex; //Field offset: 0x50
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40009DB")]
		public int backgroundRepeatInstanceListEndIndex; //Field offset: 0x54
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40009DC")]
		public Vector2 topLeftRadius; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40009DD")]
		public Vector2 topRightRadius; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40009DE")]
		public Vector2 bottomRightRadius; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40009DF")]
		public Vector2 bottomLeftRadius; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40009E0")]
		public Rect backgroundRepeatRect; //Field offset: 0x78
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40009E1")]
		public IntPtr texture; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40009E2")]
		public IntPtr sprite; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40009E3")]
		public IntPtr vectorImage; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40009E4")]
		public IntPtr spriteTexture; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40009E5")]
		public IntPtr spriteVertices; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40009E6")]
		public IntPtr spriteUVs; //Field offset: 0xB0
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x40009E7")]
		public IntPtr spriteTriangles; //Field offset: 0xB8
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x40009E8")]
		public Rect spriteGeomRect; //Field offset: 0xC0
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x40009E9")]
		public Vector2 contentSize; //Field offset: 0xD0
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x40009EA")]
		public Vector2 textureSize; //Field offset: 0xD8
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x40009EB")]
		public float texturePixelsPerPoint; //Field offset: 0xE0
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x40009EC")]
		public int leftSlice; //Field offset: 0xE4
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x40009ED")]
		public int topSlice; //Field offset: 0xE8
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x40009EE")]
		public int rightSlice; //Field offset: 0xEC
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x40009EF")]
		public int bottomSlice; //Field offset: 0xF0
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x40009F0")]
		public float sliceScale; //Field offset: 0xF4
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x40009F1")]
		public Vector4 rectInset; //Field offset: 0xF8
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x40009F2")]
		public NativeColorPage colorPage; //Field offset: 0x108
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x40009F3")]
		public int meshFlags; //Field offset: 0x110

	}


	[Address(RVA = "0x1CA2AB4", Offset = "0x1CA2AB4", Length = "0x78")]
	[ThreadSafe]
	[Token(Token = "0x6001148")]
	public static MeshWriteDataInterface MakeBorder(NativeBorderParams borderParams, float posZ) { }

	[Address(RVA = "0x1CA2B2C", Offset = "0x1CA2B2C", Length = "0x54")]
	[Token(Token = "0x600114D")]
	private static void MakeBorder_Injected(in NativeBorderParams borderParams, float posZ, out MeshWriteDataInterface ret) { }

	[Address(RVA = "0x1CA2B80", Offset = "0x1CA2B80", Length = "0x78")]
	[ThreadSafe]
	[Token(Token = "0x6001149")]
	public static MeshWriteDataInterface MakeSolidRect(NativeRectParams rectParams, float posZ) { }

	[Address(RVA = "0x1CA2BF8", Offset = "0x1CA2BF8", Length = "0x54")]
	[Token(Token = "0x600114E")]
	private static void MakeSolidRect_Injected(in NativeRectParams rectParams, float posZ, out MeshWriteDataInterface ret) { }

	[Address(RVA = "0x1CA2C4C", Offset = "0x1CA2C4C", Length = "0x78")]
	[ThreadSafe]
	[Token(Token = "0x600114A")]
	public static MeshWriteDataInterface MakeTexturedRect(NativeRectParams rectParams, float posZ) { }

	[Address(RVA = "0x1CA2CC4", Offset = "0x1CA2CC4", Length = "0x54")]
	[Token(Token = "0x600114F")]
	private static void MakeTexturedRect_Injected(in NativeRectParams rectParams, float posZ, out MeshWriteDataInterface ret) { }

	[Address(RVA = "0x1CA2F80", Offset = "0x1CA2F80", Length = "0x1B4")]
	[ThreadSafe]
	[Token(Token = "0x600114C")]
	public static MeshWriteDataInterface MakeVectorGraphics9SliceBackground(Vertex[] svgVertices, UInt16[] svgIndices, float svgWidth, float svgHeight, Rect targetRect, Vector4 sliceLTRB, Color tint, NativeColorPage colorPage) { }

	[Address(RVA = "0x1CA3134", Offset = "0x1CA3134", Length = "0x9C")]
	[Token(Token = "0x6001151")]
	private static void MakeVectorGraphics9SliceBackground_Injected(ref ManagedSpanWrapper svgVertices, ref ManagedSpanWrapper svgIndices, float svgWidth, float svgHeight, in Rect targetRect, in Vector4 sliceLTRB, in Color tint, in NativeColorPage colorPage, out MeshWriteDataInterface ret) { }

	[Address(RVA = "0x1CA2D18", Offset = "0x1CA2D18", Length = "0x1C4")]
	[ThreadSafe]
	[Token(Token = "0x600114B")]
	public static MeshWriteDataInterface MakeVectorGraphicsStretchBackground(Vertex[] svgVertices, UInt16[] svgIndices, float svgWidth, float svgHeight, Rect targetRect, Rect sourceUV, ScaleMode scaleMode, Color tint, NativeColorPage colorPage) { }

	[Address(RVA = "0x1CA2EDC", Offset = "0x1CA2EDC", Length = "0xA4")]
	[Token(Token = "0x6001150")]
	private static void MakeVectorGraphicsStretchBackground_Injected(ref ManagedSpanWrapper svgVertices, ref ManagedSpanWrapper svgIndices, float svgWidth, float svgHeight, in Rect targetRect, in Rect sourceUV, ScaleMode scaleMode, in Color tint, in NativeColorPage colorPage, out MeshWriteDataInterface ret) { }

}

