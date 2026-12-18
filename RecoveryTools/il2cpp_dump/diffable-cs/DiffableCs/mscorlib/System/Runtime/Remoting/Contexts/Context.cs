namespace System.Runtime.Remoting.Contexts;

[ComVisible(True)]
[Token(Token = "0x2000349")]
public class Context
{
	[ContextStatic]
	[Token(Token = "0x4000DB4")]
	private static Object[] local_slots; //Field offset: 0x0
	[Token(Token = "0x4000DB5")]
	private static IMessageSink default_server_context_sink; //Field offset: 0x8
	[Token(Token = "0x4000DB9")]
	private static int global_count; //Field offset: 0x10
	[Token(Token = "0x4000DBB")]
	private static LocalDataStoreMgr _localDataStoreMgr; //Field offset: 0x18
	[Token(Token = "0x4000DBC")]
	private static DynamicPropertyCollection global_dynamic_properties; //Field offset: 0x20
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DB0")]
	private int domain_id; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000DB1")]
	private int context_id; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DB2")]
	private UIntPtr static_data; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DB3")]
	private UIntPtr data; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DB6")]
	private IMessageSink server_context_sink_chain; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000DB7")]
	private IMessageSink client_context_sink_chain; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000DB8")]
	private List<IContextProperty> context_properties; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000DBA")]
	private LocalDataStoreHolder _localDataStore; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000DBD")]
	private DynamicPropertyCollection context_dynamic_properties; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000DBE")]
	private ContextCallbackObject callback_object; //Field offset: 0x50

	[Token(Token = "0x170002F0")]
	public override int ContextID
	{
		[Address(RVA = "0x11A2BE4", Offset = "0x11A2BE4", Length = "0x8")]
		[Token(Token = "0x6001AF8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002F1")]
	public override IContextProperty[] ContextProperties
	{
		[Address(RVA = "0x11A2BEC", Offset = "0x11A2BEC", Length = "0x74")]
		[Token(Token = "0x6001AF9")]
		 get { } //Length: 116
	}

	[Token(Token = "0x170002EF")]
	public static Context DefaultContext
	{
		[Address(RVA = "0x119AAC8", Offset = "0x119AAC8", Length = "0x8")]
		[Token(Token = "0x6001AF7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002F5")]
	internal bool HasDynamicSinks
	{
		[Address(RVA = "0x11A363C", Offset = "0x11A363C", Length = "0x40")]
		[Token(Token = "0x6001B02")]
		internal get { } //Length: 64
	}

	[Token(Token = "0x170002F6")]
	internal bool HasExitSinks
	{
		[Address(RVA = "0x11A0674", Offset = "0x11A0674", Length = "0xB8")]
		[Token(Token = "0x6001B03")]
		internal get { } //Length: 184
	}

	[Token(Token = "0x170002F4")]
	internal static bool HasGlobalDynamicSinks
	{
		[Address(RVA = "0x11A3514", Offset = "0x11A3514", Length = "0xA4")]
		[Token(Token = "0x6001B00")]
		internal get { } //Length: 164
	}

	[Token(Token = "0x170002F2")]
	internal bool IsDefaultContext
	{
		[Address(RVA = "0x11A2C60", Offset = "0x11A2C60", Length = "0x10")]
		[Token(Token = "0x6001AFA")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x170002F7")]
	private LocalDataStore MyLocalStore
	{
		[Address(RVA = "0x11A47B4", Offset = "0x11A47B4", Length = "0x178")]
		[Token(Token = "0x6001B0F")]
		private get { } //Length: 376
	}

	[Token(Token = "0x170002F3")]
	internal bool NeedsContextSink
	{
		[Address(RVA = "0x11A2C70", Offset = "0x11A2C70", Length = "0xE0")]
		[Token(Token = "0x6001AFB")]
		internal get { } //Length: 224
	}

	[Address(RVA = "0x11A4B44", Offset = "0x11A4B44", Length = "0x70")]
	[Token(Token = "0x6001B16")]
	private static Context() { }

	[Address(RVA = "0x11A2A88", Offset = "0x11A2A88", Length = "0x8C")]
	[Token(Token = "0x6001AF5")]
	public Context() { }

	[Address(RVA = "0x11A492C", Offset = "0x11A492C", Length = "0x64")]
	[Token(Token = "0x6001B10")]
	public static LocalDataStoreSlot AllocateDataSlot() { }

	[Address(RVA = "0x11A4990", Offset = "0x11A4990", Length = "0x6C")]
	[Token(Token = "0x6001B11")]
	public static LocalDataStoreSlot AllocateNamedDataSlot(string name) { }

	[Address(RVA = "0x119BC70", Offset = "0x119BC70", Length = "0x27C")]
	[Token(Token = "0x6001B0B")]
	internal IMessageSink CreateEnvoySink(MarshalByRefObject serverObject) { }

	[Address(RVA = "0x11A3E78", Offset = "0x11A3E78", Length = "0x7C0")]
	[Token(Token = "0x6001B0D")]
	internal static Context CreateNewContext(IConstructionCallMessage msg) { }

	[Address(RVA = "0x119C350", Offset = "0x119C350", Length = "0x1C0")]
	[Token(Token = "0x6001B0A")]
	internal IMessageSink CreateServerObjectSinkChain(MarshalByRefObject obj, bool forceInternalExecute) { }

	[Address(RVA = "0x11A4638", Offset = "0x11A4638", Length = "0x170")]
	[Token(Token = "0x6001B0E")]
	public void DoCallBack(CrossContextDelegate deleg) { }

	[Address(RVA = "0x11A2B14", Offset = "0x11A2B14", Length = "0xD0")]
	[Token(Token = "0x6001AF6")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x11A49FC", Offset = "0x11A49FC", Length = "0x6C")]
	[Token(Token = "0x6001B12")]
	public static void FreeNamedDataSlot(string name) { }

	[Address(RVA = "0x11A3A20", Offset = "0x11A3A20", Length = "0x22C")]
	[Token(Token = "0x6001B06")]
	public override void Freeze() { }

	[Address(RVA = "0x11A2BE4", Offset = "0x11A2BE4", Length = "0x8")]
	[Token(Token = "0x6001AF8")]
	public override int get_ContextID() { }

	[Address(RVA = "0x11A2BEC", Offset = "0x11A2BEC", Length = "0x74")]
	[Token(Token = "0x6001AF9")]
	public override IContextProperty[] get_ContextProperties() { }

	[Address(RVA = "0x119AAC8", Offset = "0x119AAC8", Length = "0x8")]
	[Token(Token = "0x6001AF7")]
	public static Context get_DefaultContext() { }

	[Address(RVA = "0x11A363C", Offset = "0x11A363C", Length = "0x40")]
	[Token(Token = "0x6001B02")]
	internal bool get_HasDynamicSinks() { }

	[Address(RVA = "0x11A0674", Offset = "0x11A0674", Length = "0xB8")]
	[Token(Token = "0x6001B03")]
	internal bool get_HasExitSinks() { }

	[Address(RVA = "0x11A3514", Offset = "0x11A3514", Length = "0xA4")]
	[Token(Token = "0x6001B00")]
	internal static bool get_HasGlobalDynamicSinks() { }

	[Address(RVA = "0x11A2C60", Offset = "0x11A2C60", Length = "0x10")]
	[Token(Token = "0x6001AFA")]
	internal bool get_IsDefaultContext() { }

	[Address(RVA = "0x11A47B4", Offset = "0x11A47B4", Length = "0x178")]
	[Token(Token = "0x6001B0F")]
	private LocalDataStore get_MyLocalStore() { }

	[Address(RVA = "0x11A2C70", Offset = "0x11A2C70", Length = "0xE0")]
	[Token(Token = "0x6001AFB")]
	internal bool get_NeedsContextSink() { }

	[Address(RVA = "0x11A072C", Offset = "0x11A072C", Length = "0x280")]
	[Token(Token = "0x6001B09")]
	internal IMessageSink GetClientContextSinkChain() { }

	[Address(RVA = "0x11A4AD4", Offset = "0x11A4AD4", Length = "0x30")]
	[Token(Token = "0x6001B14")]
	public static object GetData(LocalDataStoreSlot slot) { }

	[Address(RVA = "0x11A2DC8", Offset = "0x11A2DC8", Length = "0x178")]
	[Token(Token = "0x6001AFE")]
	private static DynamicPropertyCollection GetDynamicPropertyCollection(ContextBoundObject obj, Context ctx) { }

	[Address(RVA = "0x11A4A68", Offset = "0x11A4A68", Length = "0x6C")]
	[Token(Token = "0x6001B13")]
	public static LocalDataStoreSlot GetNamedDataSlot(string name) { }

	[Address(RVA = "0x11A367C", Offset = "0x11A367C", Length = "0x250")]
	[Token(Token = "0x6001B04")]
	public override IContextProperty GetProperty(string name) { }

	[Address(RVA = "0x11A3CA8", Offset = "0x11A3CA8", Length = "0x1C8")]
	[Token(Token = "0x6001B08")]
	internal IMessageSink GetServerContextSinkChain() { }

	[Address(RVA = "0x11A35B8", Offset = "0x11A35B8", Length = "0x84")]
	[Token(Token = "0x6001B01")]
	internal void NotifyDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }

	[Address(RVA = "0x11A3414", Offset = "0x11A3414", Length = "0x100")]
	[Token(Token = "0x6001AFF")]
	internal static void NotifyGlobalDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }

	[Address(RVA = "0x11A2A80", Offset = "0x11A2A80", Length = "0x4")]
	[Token(Token = "0x6001AF3")]
	private static void RegisterContext(Context ctx) { }

	[Address(RVA = "0x11A2D50", Offset = "0x11A2D50", Length = "0x78")]
	[Token(Token = "0x6001AFC")]
	public static bool RegisterDynamicProperty(IDynamicProperty prop, ContextBoundObject obj, Context ctx) { }

	[Address(RVA = "0x11A2A84", Offset = "0x11A2A84", Length = "0x4")]
	[Token(Token = "0x6001AF4")]
	private static void ReleaseContext(Context ctx) { }

	[Address(RVA = "0x11A4B04", Offset = "0x11A4B04", Length = "0x40")]
	[Token(Token = "0x6001B15")]
	public static void SetData(LocalDataStoreSlot slot, object data) { }

	[Address(RVA = "0x11A38CC", Offset = "0x11A38CC", Length = "0x154")]
	[Token(Token = "0x6001B05")]
	public override void SetProperty(IContextProperty prop) { }

	[Address(RVA = "0x11A3E70", Offset = "0x11A3E70", Length = "0x8")]
	[Token(Token = "0x6001B0C")]
	internal static Context SwitchToContext(Context newContext) { }

	[Address(RVA = "0x11A3C4C", Offset = "0x11A3C4C", Length = "0x5C")]
	[Token(Token = "0x6001B07")]
	public virtual string ToString() { }

	[Address(RVA = "0x11A322C", Offset = "0x11A322C", Length = "0x78")]
	[Token(Token = "0x6001AFD")]
	public static bool UnregisterDynamicProperty(string name, ContextBoundObject obj, Context ctx) { }

}

