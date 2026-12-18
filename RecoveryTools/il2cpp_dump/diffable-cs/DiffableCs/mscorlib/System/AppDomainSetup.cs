namespace System;

[ClassInterface(ClassInterfaceType::None (0))]
[ComVisible(True)]
[Token(Token = "0x2000177")]
public sealed class AppDomainSetup
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000611")]
	private string application_base; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000612")]
	private string application_name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000613")]
	private string cache_path; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000614")]
	private string configuration_file; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000615")]
	private string dynamic_base; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000616")]
	private string license_file; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000617")]
	private string private_bin_path; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000618")]
	private string private_bin_path_probe; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000619")]
	private string shadow_copy_directories; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400061A")]
	private string shadow_copy_files; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400061B")]
	private bool publisher_policy; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x400061C")]
	private bool path_changed; //Field offset: 0x61
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400061D")]
	private int loader_optimization; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400061E")]
	private bool disallow_binding_redirects; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x400061F")]
	private bool disallow_code_downloads; //Field offset: 0x69
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000620")]
	private object _activationArguments; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000621")]
	private object domain_initializer; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000622")]
	private object application_trust; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000623")]
	private String[] domain_initializer_args; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000624")]
	private bool disallow_appbase_probe; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000625")]
	private Byte[] configuration_bytes; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000626")]
	private Byte[] serialized_non_primitives; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000627")]
	private string manager_assembly; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000628")]
	private string manager_type; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000629")]
	private String[] partial_visible_assemblies; //Field offset: 0xB8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x400062A")]
	private string <TargetFrameworkName>k__BackingField; //Field offset: 0xC0

	[Address(RVA = "0x12DD774", Offset = "0x12DD774", Length = "0x4")]
	[Token(Token = "0x6000EC2")]
	public AppDomainSetup() { }

}

