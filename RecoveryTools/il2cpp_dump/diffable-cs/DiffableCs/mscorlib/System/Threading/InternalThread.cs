namespace System.Threading;

[Token(Token = "0x200021C")]
internal sealed class InternalThread : CriticalFinalizerObject
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009BF")]
	private int lock_thread_id; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009C0")]
	private IntPtr handle; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40009C1")]
	private IntPtr native_handle; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40009C2")]
	private IntPtr name_chars; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40009C3")]
	private int name_free; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40009C4")]
	private int name_length; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40009C5")]
	private ThreadState state; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40009C6")]
	private object abort_exc; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40009C7")]
	private int abort_state_handle; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40009C8")]
	internal long thread_id; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40009C9")]
	private IntPtr debugger_thread; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40009CA")]
	private UIntPtr static_data; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40009CB")]
	private IntPtr runtime_thread_info; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40009CC")]
	private object current_appcontext; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40009CD")]
	private object root_domain_thread; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40009CE")]
	internal Byte[] _serialized_principal; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40009CF")]
	internal int _serialized_principal_version; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40009D0")]
	private IntPtr appdomain_refs; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40009D1")]
	private int interruption_requested; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40009D2")]
	private IntPtr longlived; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40009D3")]
	internal bool threadpool_thread; //Field offset: 0xA8
	[FieldOffset(Offset = "0xA9")]
	[Token(Token = "0x40009D4")]
	private bool thread_interrupt_requested; //Field offset: 0xA9
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40009D5")]
	internal int stack_size; //Field offset: 0xAC
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40009D6")]
	internal byte apartment_state; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40009D7")]
	internal int critical_region_level; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40009D8")]
	internal int managed_id; //Field offset: 0xB8
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x40009D9")]
	private int small_id; //Field offset: 0xBC
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40009DA")]
	private IntPtr manage_callback; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40009DB")]
	private IntPtr flags; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40009DC")]
	private IntPtr thread_pinning_ref; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40009DD")]
	private IntPtr abort_protected_block_count; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40009DE")]
	private int priority; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40009DF")]
	private IntPtr owned_mutex; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40009E0")]
	private IntPtr suspended_event; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40009E1")]
	private int self_suspended; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40009E2")]
	private IntPtr thread_state; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40009E3")]
	private IntPtr netcore0; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40009E4")]
	private IntPtr netcore1; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x40009E5")]
	private IntPtr netcore2; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x40009E6")]
	private IntPtr last; //Field offset: 0x120

	[Address(RVA = "0x130672C", Offset = "0x130672C", Length = "0x10")]
	[Token(Token = "0x60012CB")]
	public InternalThread() { }

	[Address(RVA = "0x13066A8", Offset = "0x13066A8", Length = "0x84")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012CA")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x13066A4", Offset = "0x13066A4", Length = "0x4")]
	[Token(Token = "0x60012C9")]
	private void Thread_free_internal() { }

}

