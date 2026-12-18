namespace UnityEngine.Rendering;

[Token(Token = "0x200011C")]
internal class ProbeVolumeDebugColorPreferences
{
	[Token(Token = "0x400051E")]
	internal static Func<Color> GetDetailSubdivisionColor; //Field offset: 0x0
	[Token(Token = "0x400051F")]
	internal static Func<Color> GetMediumSubdivisionColor; //Field offset: 0x8
	[Token(Token = "0x4000520")]
	internal static Func<Color> GetLowSubdivisionColor; //Field offset: 0x10
	[Token(Token = "0x4000521")]
	internal static Func<Color> GetVeryLowSubdivisionColor; //Field offset: 0x18
	[Token(Token = "0x4000522")]
	internal static Func<Color> GetSparseSubdivisionColor; //Field offset: 0x20
	[Token(Token = "0x4000523")]
	internal static Func<Color> GetSparsestSubdivisionColor; //Field offset: 0x28
	[Token(Token = "0x4000524")]
	internal static Color s_DetailSubdivision; //Field offset: 0x30
	[Token(Token = "0x4000525")]
	internal static Color s_MediumSubdivision; //Field offset: 0x40
	[Token(Token = "0x4000526")]
	internal static Color s_LowSubdivision; //Field offset: 0x50
	[Token(Token = "0x4000527")]
	internal static Color s_VeryLowSubdivision; //Field offset: 0x60
	[Token(Token = "0x4000528")]
	internal static Color s_SparseSubdivision; //Field offset: 0x70
	[Token(Token = "0x4000529")]
	internal static Color s_SparsestSubdivision; //Field offset: 0x80

	[Address(RVA = "0x191D318", Offset = "0x191D318", Length = "0xA0")]
	[Token(Token = "0x600098B")]
	private static ProbeVolumeDebugColorPreferences() { }

	[Address(RVA = "0x191D3B8", Offset = "0x191D3B8", Length = "0x8")]
	[Token(Token = "0x600098C")]
	public ProbeVolumeDebugColorPreferences() { }

}

