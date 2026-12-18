namespace Mono;

[Token(Token = "0x200001A")]
internal static class RuntimeStructs
{
	[Token(Token = "0x200001D")]
	public struct GenericParamInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000096")]
		internal MonoClass* pklass; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000097")]
		internal IntPtr name; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000098")]
		internal ushort flags; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000099")]
		internal uint token; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400009A")]
		internal MonoClass** constraints; //Field offset: 0x18

	}

	[Token(Token = "0x200001E")]
	public struct GPtrArray
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009B")]
		internal IntPtr* data; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400009C")]
		internal int len; //Field offset: 0x8

	}

	[Token(Token = "0x200001C")]
	public struct MonoClass
	{

	}

	[Token(Token = "0x200001B")]
	public struct RemoteClass
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000091")]
		internal IntPtr default_vtable; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000092")]
		internal IntPtr xdomain_vtable; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000093")]
		internal MonoClass* proxy_class; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000094")]
		internal IntPtr proxy_class_name; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000095")]
		internal uint interface_count; //Field offset: 0x20

	}


}

