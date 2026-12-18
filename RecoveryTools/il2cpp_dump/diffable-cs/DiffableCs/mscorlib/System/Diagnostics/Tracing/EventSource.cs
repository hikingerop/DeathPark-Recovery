namespace System.Diagnostics.Tracing;

[Token(Token = "0x2000568")]
public class EventSource : IDisposable
{
	[Token(Token = "0x2000569")]
	private struct EventData
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40016EE")]
		private IntPtr <DataPointer>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40016EF")]
		private int <Size>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40016F0")]
		private int <Reserved>k__BackingField; //Field offset: 0xC

		[Token(Token = "0x17000602")]
		public IntPtr DataPointer
		{
			[Address(RVA = "0x1244B20", Offset = "0x1244B20", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002849")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000604")]
		internal int Reserved
		{
			[Address(RVA = "0x1244B30", Offset = "0x1244B30", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600284B")]
			internal set { } //Length: 8
		}

		[Token(Token = "0x17000603")]
		public int Size
		{
			[Address(RVA = "0x1244B28", Offset = "0x1244B28", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600284A")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1244B20", Offset = "0x1244B20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002849")]
		public void set_DataPointer(IntPtr value) { }

		[Address(RVA = "0x1244B30", Offset = "0x1244B30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600284B")]
		internal void set_Reserved(int value) { }

		[Address(RVA = "0x1244B28", Offset = "0x1244B28", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600284A")]
		public void set_Size(int value) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40016ED")]
	private string <Name>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000601")]
	private string Name
	{
		[Address(RVA = "0x12444B4", Offset = "0x12444B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600283B")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1244398", Offset = "0x1244398", Length = "0x3C")]
	[Token(Token = "0x6002837")]
	protected EventSource() { }

	[Address(RVA = "0x12443D4", Offset = "0x12443D4", Length = "0x28")]
	[Token(Token = "0x6002838")]
	public EventSource(string eventSourceName) { }

	[Address(RVA = "0x12443FC", Offset = "0x12443FC", Length = "0x28")]
	[Token(Token = "0x6002839")]
	internal EventSource(Guid eventSourceGuid, string eventSourceName) { }

	[Address(RVA = "0x12444CC", Offset = "0x12444CC", Length = "0x6C")]
	[Token(Token = "0x600283E")]
	public override void Dispose() { }

	[Address(RVA = "0x1244538", Offset = "0x1244538", Length = "0x4")]
	[Token(Token = "0x600283F")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1244424", Offset = "0x1244424", Length = "0x90")]
	[Token(Token = "0x600283A")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x12444BC", Offset = "0x12444BC", Length = "0x8")]
	[Token(Token = "0x600283C")]
	public bool IsEnabled() { }

	[Address(RVA = "0x12444C4", Offset = "0x12444C4", Length = "0x8")]
	[Token(Token = "0x600283D")]
	public bool IsEnabled(EventLevel level, EventKeywords keywords) { }

	[Address(RVA = "0x12444B4", Offset = "0x12444B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600283B")]
	private void set_Name(string value) { }

	[Address(RVA = "0x1244A30", Offset = "0x1244A30", Length = "0xEC")]
	[Token(Token = "0x6002847")]
	protected void WriteEvent(int eventId, string arg1, string arg2, string arg3) { }

	[Address(RVA = "0x124453C", Offset = "0x124453C", Length = "0xB0")]
	[Token(Token = "0x6002840")]
	protected void WriteEvent(int eventId, int arg1) { }

	[Address(RVA = "0x12445F0", Offset = "0x12445F0", Length = "0x8C")]
	[Token(Token = "0x6002841")]
	protected void WriteEvent(int eventId, string arg1) { }

	[Address(RVA = "0x124467C", Offset = "0x124467C", Length = "0xF0")]
	[Token(Token = "0x6002842")]
	protected void WriteEvent(int eventId, int arg1, int arg2) { }

	[Address(RVA = "0x124476C", Offset = "0x124476C", Length = "0x138")]
	[Token(Token = "0x6002843")]
	protected void WriteEvent(int eventId, int arg1, int arg2, int arg3) { }

	[Address(RVA = "0x12448A4", Offset = "0x12448A4", Length = "0xB0")]
	[Token(Token = "0x6002844")]
	protected void WriteEvent(int eventId, long arg1) { }

	[Address(RVA = "0x1244954", Offset = "0x1244954", Length = "0xDC")]
	[Token(Token = "0x6002845")]
	protected void WriteEvent(int eventId, long arg1, string arg2) { }

	[Address(RVA = "0x12445EC", Offset = "0x12445EC", Length = "0x4")]
	[Token(Token = "0x6002846")]
	protected void WriteEvent(int eventId, Object[] args) { }

	[Address(RVA = "0x1244B1C", Offset = "0x1244B1C", Length = "0x4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002848")]
	protected void WriteEventCore(int eventId, int eventDataCount, EventData* data) { }

}

