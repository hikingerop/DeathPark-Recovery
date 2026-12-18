namespace GooglePlayGames.Android;

[Token(Token = "0x200003C")]
internal class AndroidEventsClient : IEventsClient
{
	[CompilerGenerated]
	[Token(Token = "0x200003D")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000AB")]
		public Action<ResponseStatus, List`1<IEvent>> callback; //Field offset: 0x10

		[Address(RVA = "0x10E1D34", Offset = "0x10E1D34", Length = "0x8")]
		[Token(Token = "0x6000140")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0x10E25C8", Offset = "0x10E25C8", Length = "0x61C")]
		[Token(Token = "0x6000141")]
		internal void <FetchAllEvents>b__0(AndroidJavaObject annotatedData) { }

		[Address(RVA = "0x10E2BE4", Offset = "0x10E2BE4", Length = "0xA4")]
		[Token(Token = "0x6000142")]
		internal void <FetchAllEvents>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003E")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000AC")]
		public Action<ResponseStatus, IEvent> callback; //Field offset: 0x10

		[Address(RVA = "0x10E2098", Offset = "0x10E2098", Length = "0x8")]
		[Token(Token = "0x6000143")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x10E2C88", Offset = "0x10E2C88", Length = "0x628")]
		[Token(Token = "0x6000144")]
		internal void <FetchEvent>b__0(AndroidJavaObject annotatedData) { }

		[Address(RVA = "0x10E32B0", Offset = "0x10E32B0", Length = "0xA4")]
		[Token(Token = "0x6000145")]
		internal void <FetchEvent>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003F")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000AD")]
		public Action<T1, T2> toConvert; //Field offset: 0x0

		[Address(RVA = "0xF70310", Offset = "0xF70310", Length = "0x8")]
		[Token(Token = "0x6000146")]
		public <>c__DisplayClass5_0`2() { }

		[Address(RVA = "0xF70318", Offset = "0xF70318", Length = "0x224")]
		[Token(Token = "0x6000147")]
		internal void <ToOnGameThread>b__0(T1 val1, T2 val2) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000040")]
	private sealed class <>c__DisplayClass5_1
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000AE")]
		public T1 val1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000AF")]
		public T2 val2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B0")]
		public <>c__DisplayClass5_0<T1, T2> CS$<>8__locals1; //Field offset: 0x0

		[Address(RVA = "0xF7053C", Offset = "0xF7053C", Length = "0x8")]
		[Token(Token = "0x6000148")]
		public <>c__DisplayClass5_1`2() { }

		[Address(RVA = "0xF70544", Offset = "0xF70544", Length = "0x164")]
		[Token(Token = "0x6000149")]
		internal void <ToOnGameThread>b__1() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000AA")]
	private AndroidJavaObject mEventsClient; //Field offset: 0x10

	[Address(RVA = "0x10DCA90", Offset = "0x10DCA90", Length = "0x220")]
	[Token(Token = "0x600013A")]
	public AndroidEventsClient() { }

	[Address(RVA = "0x10E21BC", Offset = "0x10E21BC", Length = "0x40C")]
	[Token(Token = "0x600013F")]
	private static Event CreateEvent(AndroidJavaObject eventJava) { }

	[Address(RVA = "0x10E1A38", Offset = "0x10E1A38", Length = "0x2FC")]
	[Token(Token = "0x600013B")]
	public override void FetchAllEvents(DataSource source, Action<ResponseStatus, List`1<IEvent>> callback) { }

	[Address(RVA = "0x10E1D3C", Offset = "0x10E1D3C", Length = "0x35C")]
	[Token(Token = "0x600013C")]
	public override void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback) { }

	[Address(RVA = "0x10E20A0", Offset = "0x10E20A0", Length = "0x11C")]
	[Token(Token = "0x600013D")]
	public override void IncrementEvent(string eventId, uint stepsToIncrement) { }

	[Address(RVA = "0xEF1818", Offset = "0xEF1818", Length = "0x98")]
	[Token(Token = "0x600013E")]
	private static Action<T1, T2> ToOnGameThread(Action<T1, T2> toConvert) { }

}

