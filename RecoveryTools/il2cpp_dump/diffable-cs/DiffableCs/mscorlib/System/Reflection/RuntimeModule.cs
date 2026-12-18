namespace System.Reflection;

[ClassInterface(ClassInterfaceType::None (0))]
[ComDefaultInterface(typeof(_Module))]
[ComVisible(True)]
[Token(Token = "0x20004F0")]
internal class RuntimeModule : Module
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013DA")]
	internal IntPtr _impl; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013DB")]
	internal Assembly assembly; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013DC")]
	internal string fqname; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013DD")]
	internal string name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40013DE")]
	internal string scopename; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40013DF")]
	internal bool is_resource; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40013E0")]
	internal int token; //Field offset: 0x3C

	[Token(Token = "0x170004E7")]
	public virtual Assembly Assembly
	{
		[Address(RVA = "0x11F3EE0", Offset = "0x11F3EE0", Length = "0x8")]
		[Token(Token = "0x600240B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004E9")]
	public virtual Guid ModuleVersionId
	{
		[Address(RVA = "0x11F3EF0", Offset = "0x11F3EF0", Length = "0x10")]
		[Token(Token = "0x600240D")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170004E8")]
	public virtual string ScopeName
	{
		[Address(RVA = "0x11F3EE8", Offset = "0x11F3EE8", Length = "0x8")]
		[Token(Token = "0x600240C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11F41E0", Offset = "0x11F41E0", Length = "0x58")]
	[Token(Token = "0x6002416")]
	public RuntimeModule() { }

	[Address(RVA = "0x11F3EE0", Offset = "0x11F3EE0", Length = "0x8")]
	[Token(Token = "0x600240B")]
	public virtual Assembly get_Assembly() { }

	[Address(RVA = "0x11F3EF0", Offset = "0x11F3EF0", Length = "0x10")]
	[Token(Token = "0x600240D")]
	public virtual Guid get_ModuleVersionId() { }

	[Address(RVA = "0x11F3EE8", Offset = "0x11F3EE8", Length = "0x8")]
	[Token(Token = "0x600240C")]
	public virtual string get_ScopeName() { }

	[Address(RVA = "0x11F3F08", Offset = "0x11F3F08", Length = "0x68")]
	[Token(Token = "0x600240F")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F3F70", Offset = "0x11F3F70", Length = "0x70")]
	[Token(Token = "0x6002410")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F41DC", Offset = "0x11F41DC", Length = "0x4")]
	[Token(Token = "0x6002415")]
	private static void GetGuidInternal(IntPtr module, Byte[] guid) { }

	[Address(RVA = "0x11F415C", Offset = "0x11F415C", Length = "0x80")]
	[Token(Token = "0x6002414")]
	internal virtual Guid GetModuleVersionId() { }

	[Address(RVA = "0x11F4050", Offset = "0x11F4050", Length = "0x94")]
	[Token(Token = "0x6002412")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11F40E4", Offset = "0x11F40E4", Length = "0x78")]
	[Token(Token = "0x6002413")]
	internal RuntimeAssembly GetRuntimeAssembly() { }

	[Address(RVA = "0x11F3FE0", Offset = "0x11F3FE0", Length = "0x70")]
	[Token(Token = "0x6002411")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F3F00", Offset = "0x11F3F00", Length = "0x8")]
	[Token(Token = "0x600240E")]
	public virtual bool IsResource() { }

}

