namespace System.Buffers;

[EventSource(Guid = "0866B2B8-5CEF-5DB9-2612-0C0FFD814A44", Name = "System.Buffers.ArrayPoolEventSource")]
[Token(Token = "0x20005FA")]
internal sealed class ArrayPoolEventSource : EventSource
{
	[Token(Token = "0x20005FB")]
	public enum BufferAllocatedReason
	{
		Pooled = 0,
		OverMaximumSize = 1,
		PoolExhausted = 2,
	}

	[Token(Token = "0x4001811")]
	internal static readonly ArrayPoolEventSource Log; //Field offset: 0x0

	[Address(RVA = "0x1255484", Offset = "0x1255484", Length = "0x58")]
	[Token(Token = "0x6002CF1")]
	private static ArrayPoolEventSource() { }

	[Address(RVA = "0x12551B4", Offset = "0x12551B4", Length = "0xAC")]
	[Token(Token = "0x6002CEB")]
	private ArrayPoolEventSource() { }

	[Address(RVA = "0x125534C", Offset = "0x125534C", Length = "0x10C")]
	[Event(2, Level = EventLevel::Informational (4))]
	[Token(Token = "0x6002CED")]
	internal void BufferAllocated(int bufferId, int bufferSize, int poolId, int bucketId, BufferAllocatedReason reason) { }

	[Address(RVA = "0x1255260", Offset = "0x1255260", Length = "0xEC")]
	[Event(1, Level = EventLevel::Verbose (5))]
	[Token(Token = "0x6002CEC")]
	internal void BufferRented(int bufferId, int bufferSize, int poolId, int bucketId) { }

	[Address(RVA = "0x1255458", Offset = "0x1255458", Length = "0x10")]
	[Event(3, Level = EventLevel::Verbose (5))]
	[Token(Token = "0x6002CEE")]
	internal void BufferReturned(int bufferId, int bufferSize, int poolId) { }

	[Address(RVA = "0x1255468", Offset = "0x1255468", Length = "0x10")]
	[Event(4, Level = EventLevel::Informational (4))]
	[Token(Token = "0x6002CEF")]
	internal void BufferTrimmed(int bufferId, int bufferSize, int poolId) { }

	[Address(RVA = "0x1255478", Offset = "0x1255478", Length = "0xC")]
	[Event(5, Level = EventLevel::Informational (4))]
	[Token(Token = "0x6002CF0")]
	internal void BufferTrimPoll(int milliseconds, int pressure) { }

}

