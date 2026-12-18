namespace System;

[Obsolete("System.CurrentSystemTimeZone has been deprecated.  Please investigate the use of System.TimeZoneInfo.Local instead.")]
[Token(Token = "0x200009F")]
internal class CurrentSystemTimeZone : TimeZone
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000212")]
	private long m_ticksOffset; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000213")]
	private string m_standardName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000214")]
	private string m_daylightName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000215")]
	private readonly Hashtable m_CachedDaylightChanges; //Field offset: 0x28

	[Address(RVA = "0x1275BD4", Offset = "0x1275BD4", Length = "0xF0")]
	[Token(Token = "0x6000574")]
	internal CurrentSystemTimeZone() { }

	[Address(RVA = "0x1275CC4", Offset = "0x1275CC4", Length = "0x4")]
	[Token(Token = "0x6000575")]
	public static bool GetTimeZoneData(int year, out Int64[] data, out String[] names, out bool daylight_inverted) { }

}

