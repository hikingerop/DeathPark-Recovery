namespace System.Collections.Concurrent;

[EventSource(Name = "System.Collections.Concurrent.ConcurrentCollectionsEventSource", Guid = "35167F8E-49B2-4b96-AB86-435B59336B5E")]
[Token(Token = "0x20005A9")]
internal sealed class CDSCollectionETWBCLProvider : EventSource
{
	[Token(Token = "0x400178C")]
	public static CDSCollectionETWBCLProvider Log; //Field offset: 0x0

	[Address(RVA = "0x1254B78", Offset = "0x1254B78", Length = "0x58")]
	[Token(Token = "0x6002A44")]
	private static CDSCollectionETWBCLProvider() { }

	[Address(RVA = "0x1254B70", Offset = "0x1254B70", Length = "0x4")]
	[Token(Token = "0x6002A42")]
	private CDSCollectionETWBCLProvider() { }

	[Address(RVA = "0x1254B74", Offset = "0x1254B74", Length = "0x4")]
	[Event(3, Level = EventLevel::Warning (3))]
	[Token(Token = "0x6002A43")]
	public void ConcurrentDictionary_AcquiringAllLocks(int numOfBuckets) { }

}

