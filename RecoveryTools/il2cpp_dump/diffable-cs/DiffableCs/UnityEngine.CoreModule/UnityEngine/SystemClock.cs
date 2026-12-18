namespace UnityEngine;

[Token(Token = "0x20001AE")]
[VisibleToOtherModules]
internal class SystemClock
{
	[Token(Token = "0x400062B")]
	private static readonly DateTime s_Epoch; //Field offset: 0x0

	[Token(Token = "0x170001F2")]
	public static DateTime now
	{
		[Address(RVA = "0x1A3C410", Offset = "0x1A3C410", Length = "0x50")]
		[Token(Token = "0x6000BCE")]
		 get { } //Length: 80
	}

	[Address(RVA = "0x1A3C460", Offset = "0x1A3C460", Length = "0x7C")]
	[Token(Token = "0x6000BCF")]
	private static SystemClock() { }

	[Address(RVA = "0x1A3C410", Offset = "0x1A3C410", Length = "0x50")]
	[Token(Token = "0x6000BCE")]
	public static DateTime get_now() { }

}

