namespace Unity.Burst;

[Token(Token = "0x2000015")]
internal static class SharedStatic
{
	[Token(Token = "0x2000016")]
	public class PreserveAttribute : Attribute
	{

		[Address(RVA = "0x17A8780", Offset = "0x17A8780", Length = "0x8")]
		[Token(Token = "0x6000059")]
		public PreserveAttribute() { }

	}


	[Address(RVA = "0x17A8730", Offset = "0x17A8730", Length = "0x50")]
	[Preserve]
	[Token(Token = "0x6000058")]
	public static Void* GetOrCreateSharedStaticInternal(long getHashCode64, long getSubHashCode64, uint sizeOf, uint alignment) { }

}

