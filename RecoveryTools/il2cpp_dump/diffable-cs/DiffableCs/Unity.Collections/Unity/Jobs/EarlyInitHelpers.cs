namespace Unity.Jobs;

[Token(Token = "0x2000004")]
public class EarlyInitHelpers
{
	[Token(Token = "0x2000005")]
	internal sealed class EarlyInitFunction : MulticastDelegate
	{

		[Address(RVA = "0x17A8A58", Offset = "0x17A8A58", Length = "0x88")]
		[Token(Token = "0x6000006")]
		public EarlyInitFunction(object object, IntPtr method) { }

		[Address(RVA = "0x17A8AE0", Offset = "0x17A8AE0", Length = "0x14")]
		[Token(Token = "0x6000007")]
		public override void Invoke() { }

	}

	[Token(Token = "0x4000001")]
	private static List<EarlyInitFunction> s_PendingDelegates; //Field offset: 0x0

	[Address(RVA = "0x17A87FC", Offset = "0x17A87FC", Length = "0x4")]
	[Token(Token = "0x6000003")]
	private static EarlyInitHelpers() { }

	[Address(RVA = "0x17A8800", Offset = "0x17A8800", Length = "0x1E0")]
	[Token(Token = "0x6000004")]
	public static void FlushEarlyInits() { }

	[Address(RVA = "0x17A89E0", Offset = "0x17A89E0", Length = "0x78")]
	[Token(Token = "0x6000005")]
	public static void JobReflectionDataCreationFailed(Exception ex) { }

}

