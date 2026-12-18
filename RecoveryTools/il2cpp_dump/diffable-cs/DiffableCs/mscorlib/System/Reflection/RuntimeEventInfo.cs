namespace System.Reflection;

[Token(Token = "0x20004EA")]
internal sealed class RuntimeEventInfo : EventInfo, ISerializable
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013C8")]
	private IntPtr klass; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013C9")]
	private IntPtr handle; //Field offset: 0x20

	[Token(Token = "0x170004BB")]
	internal BindingFlags BindingFlags
	{
		[Address(RVA = "0x11F0168", Offset = "0x11F0168", Length = "0x4")]
		[Token(Token = "0x600236F")]
		internal get { } //Length: 4
	}

	[Token(Token = "0x170004BD")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11F05D4", Offset = "0x11F05D4", Length = "0x2C")]
		[Token(Token = "0x6002378")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170004C0")]
	public virtual int MetadataToken
	{
		[Address(RVA = "0x11F0834", Offset = "0x11F0834", Length = "0x4")]
		[Token(Token = "0x6002380")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004BA")]
	public virtual Module Module
	{
		[Address(RVA = "0x11F0148", Offset = "0x11F0148", Length = "0x4")]
		[Token(Token = "0x600236E")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004BF")]
	public virtual string Name
	{
		[Address(RVA = "0x11F062C", Offset = "0x11F062C", Length = "0x2C")]
		[Token(Token = "0x600237A")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170004BE")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11F0600", Offset = "0x11F0600", Length = "0x2C")]
		[Token(Token = "0x6002379")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170004BC")]
	private RuntimeType ReflectedTypeInternal
	{
		[Address(RVA = "0x11F0368", Offset = "0x11F0368", Length = "0x84")]
		[Token(Token = "0x6002371")]
		private get { } //Length: 132
	}

	[Address(RVA = "0x11F083C", Offset = "0x11F083C", Length = "0x8")]
	[Token(Token = "0x6002382")]
	public RuntimeEventInfo() { }

	[Address(RVA = "0x11F0168", Offset = "0x11F0168", Length = "0x4")]
	[Token(Token = "0x600236F")]
	internal BindingFlags get_BindingFlags() { }

	[Address(RVA = "0x11F05D4", Offset = "0x11F05D4", Length = "0x2C")]
	[Token(Token = "0x6002378")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11F0108", Offset = "0x11F0108", Length = "0x4")]
	[Token(Token = "0x600236C")]
	private static void get_event_info(RuntimeEventInfo ev, out MonoEventInfo info) { }

	[Address(RVA = "0x11F0838", Offset = "0x11F0838", Length = "0x4")]
	[Token(Token = "0x6002381")]
	internal static int get_metadata_token(RuntimeEventInfo monoEvent) { }

	[Address(RVA = "0x11F0834", Offset = "0x11F0834", Length = "0x4")]
	[Token(Token = "0x6002380")]
	public virtual int get_MetadataToken() { }

	[Address(RVA = "0x11F0148", Offset = "0x11F0148", Length = "0x4")]
	[Token(Token = "0x600236E")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x11F062C", Offset = "0x11F062C", Length = "0x2C")]
	[Token(Token = "0x600237A")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F0600", Offset = "0x11F0600", Length = "0x2C")]
	[Token(Token = "0x6002379")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11F0368", Offset = "0x11F0368", Length = "0x84")]
	[Token(Token = "0x6002371")]
	private RuntimeType get_ReflectedTypeInternal() { }

	[Address(RVA = "0x11F0484", Offset = "0x11F0484", Length = "0x70")]
	[Token(Token = "0x6002375")]
	public virtual MethodInfo GetAddMethod(bool nonPublic) { }

	[Address(RVA = "0x11F016C", Offset = "0x11F016C", Length = "0x178")]
	[Token(Token = "0x6002374")]
	internal BindingFlags GetBindingFlags() { }

	[Address(RVA = "0x11F07C0", Offset = "0x11F07C0", Length = "0x70")]
	[Token(Token = "0x600237E")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F0758", Offset = "0x11F0758", Length = "0x68")]
	[Token(Token = "0x600237D")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F0830", Offset = "0x11F0830", Length = "0x4")]
	[Token(Token = "0x600237F")]
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	[Address(RVA = "0x11F02E4", Offset = "0x11F02E4", Length = "0x84")]
	[Token(Token = "0x6002370")]
	internal RuntimeType GetDeclaringTypeInternal() { }

	[Address(RVA = "0x11F010C", Offset = "0x11F010C", Length = "0x3C")]
	[Token(Token = "0x600236D")]
	internal static MonoEventInfo GetEventInfo(RuntimeEventInfo ev) { }

	[Address(RVA = "0x11F03EC", Offset = "0x11F03EC", Length = "0x98")]
	[Token(Token = "0x6002373")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11F04F4", Offset = "0x11F04F4", Length = "0x70")]
	[Token(Token = "0x6002376")]
	public virtual MethodInfo GetRaiseMethod(bool nonPublic) { }

	[Address(RVA = "0x11F0564", Offset = "0x11F0564", Length = "0x70")]
	[Token(Token = "0x6002377")]
	public virtual MethodInfo GetRemoveMethod(bool nonPublic) { }

	[Address(RVA = "0x11F014C", Offset = "0x11F014C", Length = "0x1C")]
	[Token(Token = "0x6002372")]
	internal RuntimeModule GetRuntimeModule() { }

	[Address(RVA = "0x11F06E8", Offset = "0x11F06E8", Length = "0x70")]
	[Token(Token = "0x600237C")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F0658", Offset = "0x11F0658", Length = "0x90")]
	[Token(Token = "0x600237B")]
	public virtual string ToString() { }

}

