namespace System.Threading.Tasks;

[Token(Token = "0x2000258")]
internal class TaskExceptionHolder
{
	[Token(Token = "0x4000A8D")]
	private static readonly bool s_failFastOnUnobservedException; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A8E")]
	private readonly Task m_task; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A8F")]
	private LowLevelListWithIList<ExceptionDispatchInfo> m_faultExceptions; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A90")]
	private ExceptionDispatchInfo m_cancellationException; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A91")]
	private bool m_isHandled; //Field offset: 0x28

	[Token(Token = "0x170001F5")]
	internal bool ContainsFaultList
	{
		[Address(RVA = "0x130B710", Offset = "0x130B710", Length = "0x1C")]
		[Token(Token = "0x6001444")]
		internal get { } //Length: 28
	}

	[Address(RVA = "0x131358C", Offset = "0x131358C", Length = "0x48")]
	[Token(Token = "0x600144D")]
	private static TaskExceptionHolder() { }

	[Address(RVA = "0x130BB04", Offset = "0x130BB04", Length = "0x28")]
	[Token(Token = "0x6001441")]
	internal TaskExceptionHolder(Task task) { }

	[Address(RVA = "0x130BB2C", Offset = "0x130BB2C", Length = "0xC")]
	[Token(Token = "0x6001445")]
	internal void Add(object exceptionObject, bool representsCancellation) { }

	[Address(RVA = "0x1313054", Offset = "0x1313054", Length = "0x4C0")]
	[Token(Token = "0x6001447")]
	private void AddFaultException(object exceptionObject) { }

	[Address(RVA = "0x130BB38", Offset = "0x130BB38", Length = "0x1B4")]
	[Token(Token = "0x600144A")]
	internal AggregateException CreateExceptionObject(bool calledFromFinalizer, Exception includeThisException) { }

	[Address(RVA = "0x1312C04", Offset = "0x1312C04", Length = "0x1F4")]
	[Token(Token = "0x6001443")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x130B710", Offset = "0x130B710", Length = "0x1C")]
	[Token(Token = "0x6001444")]
	internal bool get_ContainsFaultList() { }

	[Address(RVA = "0x1313584", Offset = "0x1313584", Length = "0x8")]
	[Token(Token = "0x600144C")]
	internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo() { }

	[Address(RVA = "0x130BE0C", Offset = "0x130BE0C", Length = "0x8C")]
	[Token(Token = "0x600144B")]
	internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos() { }

	[Address(RVA = "0x130B8E4", Offset = "0x130B8E4", Length = "0x7C")]
	[Token(Token = "0x6001449")]
	internal void MarkAsHandled(bool calledFromFinalizer) { }

	[Address(RVA = "0x1313514", Offset = "0x1313514", Length = "0x70")]
	[Token(Token = "0x6001448")]
	private void MarkAsUnhandled() { }

	[Address(RVA = "0x1312F98", Offset = "0x1312F98", Length = "0xBC")]
	[Token(Token = "0x6001446")]
	private void SetCancellationException(object exceptionObject) { }

	[Address(RVA = "0x1312BFC", Offset = "0x1312BFC", Length = "0x8")]
	[Token(Token = "0x6001442")]
	private static bool ShouldFailFastOnUnobservedException() { }

}

