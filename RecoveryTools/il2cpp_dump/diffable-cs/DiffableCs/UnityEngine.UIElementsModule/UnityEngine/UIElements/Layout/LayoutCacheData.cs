namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x2000590")]
internal struct LayoutCacheData
{
	[Token(Token = "0x40013E8")]
	public static LayoutCacheData Default; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40013E9")]
	public uint NextCachedMeasurementsIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40013EA")]
	public FixedBuffer16<LayoutCachedMeasurement> cachedMeasurements; //Field offset: 0x4
	[FieldOffset(Offset = "0x204")]
	[Token(Token = "0x40013EB")]
	public LayoutCachedMeasurement CachedLayout; //Field offset: 0x204

	[Address(RVA = "0x1BF25E0", Offset = "0x1BF25E0", Length = "0xA0")]
	[Token(Token = "0x6002780")]
	private static LayoutCacheData() { }

}

