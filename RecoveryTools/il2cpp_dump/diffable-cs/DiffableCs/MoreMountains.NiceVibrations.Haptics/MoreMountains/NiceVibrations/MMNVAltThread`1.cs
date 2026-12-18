namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200000B")]
public class MMNVAltThread
{
	[Token(Token = "0x4000018")]
	private static Thread _altThread; //Field offset: 0x0
	[Token(Token = "0x4000019")]
	private static bool _threadShouldStop; //Field offset: 0x0
	[Token(Token = "0x400001A")]
	private static List<Action`1<T>> _methodsList; //Field offset: 0x0
	[Token(Token = "0x400001B")]
	private static List<T> _argumentsList; //Field offset: 0x0

	[Address(RVA = "0x1019C08", Offset = "0x1019C08", Length = "0x1A0")]
	[Token(Token = "0x600000F")]
	private static MMNVAltThread`1() { }

	[Address(RVA = "0x1019C00", Offset = "0x1019C00", Length = "0x8")]
	[Token(Token = "0x600000E")]
	public MMNVAltThread`1() { }

	[Address(RVA = "0x1019DA8", Offset = "0x1019DA8", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6000010")]
	private void <Run>b__4_0() { }

	[Address(RVA = "0x1019800", Offset = "0x1019800", Length = "0x118")]
	[Token(Token = "0x600000C")]
	public void CloseThread() { }

	[Address(RVA = "0x1019918", Offset = "0x1019918", Length = "0x2E8")]
	[Token(Token = "0x600000D")]
	private void Process() { }

	[Address(RVA = "0x101957C", Offset = "0x101957C", Length = "0x284")]
	[Token(Token = "0x600000B")]
	public void Run(Action<T> method, T arguments) { }

}

