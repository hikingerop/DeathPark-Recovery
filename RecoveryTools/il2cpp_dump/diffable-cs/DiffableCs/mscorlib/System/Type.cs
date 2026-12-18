namespace System;

[Token(Token = "0x200011C")]
public abstract class Type : MemberInfo
{
	[Token(Token = "0x40003BE")]
	private static Binder s_defaultBinder; //Field offset: 0x0
	[Token(Token = "0x40003BF")]
	public static readonly char Delimiter; //Field offset: 0x8
	[Token(Token = "0x40003C0")]
	public static readonly Type[] EmptyTypes; //Field offset: 0x10
	[Token(Token = "0x40003C1")]
	public static readonly object Missing; //Field offset: 0x18
	[Token(Token = "0x40003C2")]
	public static readonly MemberFilter FilterAttribute; //Field offset: 0x20
	[Token(Token = "0x40003C3")]
	public static readonly MemberFilter FilterName; //Field offset: 0x28
	[Token(Token = "0x40003C4")]
	public static readonly MemberFilter FilterNameIgnoreCase; //Field offset: 0x30
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003C5")]
	internal RuntimeTypeHandle _impl; //Field offset: 0x10

	[Token(Token = "0x170000C1")]
	public abstract Assembly Assembly
	{
		[Token(Token = "0x6000A4B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000BF")]
	public abstract string AssemblyQualifiedName
	{
		[Token(Token = "0x6000A49")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000D6")]
	public override TypeAttributes Attributes
	{
		[Address(RVA = "0x12B1868", Offset = "0x12B1868", Length = "0x10")]
		[Token(Token = "0x6000A69")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000E8")]
	public abstract Type BaseType
	{
		[Token(Token = "0x6000AA5")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000BB")]
	public override bool ContainsGenericParameters
	{
		[Address(RVA = "0x12B06A8", Offset = "0x12B06A8", Length = "0x100")]
		[Token(Token = "0x6000A3C")]
		 get { } //Length: 256
	}

	[Token(Token = "0x170000C5")]
	public override MethodBase DeclaringMethod
	{
		[Address(RVA = "0x12B141C", Offset = "0x12B141C", Length = "0x8")]
		[Token(Token = "0x6000A4F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C4")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x12B1414", Offset = "0x12B1414", Length = "0x8")]
		[Token(Token = "0x6000A4E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000E9")]
	public static Binder DefaultBinder
	{
		[Address(RVA = "0x12B2820", Offset = "0x12B2820", Length = "0xC4")]
		[Token(Token = "0x6000AB6")]
		 get { } //Length: 196
	}

	[Token(Token = "0x170000C0")]
	public abstract string FullName
	{
		[Token(Token = "0x6000A4A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000EC")]
	internal string FullNameOrDefault
	{
		[Address(RVA = "0x12B2AE8", Offset = "0x12B2AE8", Length = "0x120")]
		[Token(Token = "0x6000AC3")]
		internal get { } //Length: 288
	}

	[Token(Token = "0x170000D5")]
	public override GenericParameterAttributes GenericParameterAttributes
	{
		[Address(RVA = "0x12B17B8", Offset = "0x12B17B8", Length = "0x38")]
		[Token(Token = "0x6000A67")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170000D4")]
	public override int GenericParameterPosition
	{
		[Address(RVA = "0x12B176C", Offset = "0x12B176C", Length = "0x4C")]
		[Token(Token = "0x6000A66")]
		 get { } //Length: 76
	}

	[Token(Token = "0x170000D3")]
	public override Type[] GenericTypeArguments
	{
		[Address(RVA = "0x12B163C", Offset = "0x12B163C", Length = "0xE4")]
		[Token(Token = "0x6000A64")]
		 get { } //Length: 228
	}

	[Token(Token = "0x170000D2")]
	public override bool HasElementType
	{
		[Address(RVA = "0x12B07A8", Offset = "0x12B07A8", Length = "0x10")]
		[Token(Token = "0x6000A5F")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000ED")]
	internal string InternalNameIfAvailable
	{
		[Address(RVA = "0x12B2C08", Offset = "0x12B2C08", Length = "0x20")]
		[Token(Token = "0x6000AC6")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x170000D7")]
	public override bool IsAbstract
	{
		[Address(RVA = "0x12B1878", Offset = "0x12B1878", Length = "0x20")]
		[Token(Token = "0x6000A6B")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000C8")]
	public override bool IsArray
	{
		[Address(RVA = "0x12B142C", Offset = "0x12B142C", Length = "0x10")]
		[Token(Token = "0x6000A52")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000C9")]
	public override bool IsByRef
	{
		[Address(RVA = "0x12B143C", Offset = "0x12B143C", Length = "0x10")]
		[Token(Token = "0x6000A54")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000D9")]
	public override bool IsClass
	{
		[Address(RVA = "0x12B18B8", Offset = "0x12B18B8", Length = "0x48")]
		[Token(Token = "0x6000A6D")]
		 get { } //Length: 72
	}

	[Token(Token = "0x170000E1")]
	public override bool IsCollectible
	{
		[Address(RVA = "0x12B1A20", Offset = "0x12B1A20", Length = "0x8")]
		[Token(Token = "0x6000A77")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000DF")]
	public override bool IsCOMObject
	{
		[Address(RVA = "0x12B1984", Offset = "0x12B1984", Length = "0x10")]
		[Token(Token = "0x6000A73")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000CB")]
	public override bool IsConstructedGenericType
	{
		[Address(RVA = "0x12B145C", Offset = "0x12B145C", Length = "0x24")]
		[Token(Token = "0x6000A58")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170000E0")]
	public override bool IsContextful
	{
		[Address(RVA = "0x12B1994", Offset = "0x12B1994", Length = "0x10")]
		[Token(Token = "0x6000A75")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000E2")]
	public override bool IsEnum
	{
		[Address(RVA = "0x12B1A28", Offset = "0x12B1A28", Length = "0x54")]
		[Token(Token = "0x6000A78")]
		 get { } //Length: 84
	}

	[Token(Token = "0x170000DE")]
	public override bool IsExplicitLayout
	{
		[Address(RVA = "0x12B195C", Offset = "0x12B195C", Length = "0x28")]
		[Token(Token = "0x6000A72")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000CD")]
	public override bool IsGenericMethodParameter
	{
		[Address(RVA = "0x12B14DC", Offset = "0x12B14DC", Length = "0x4C")]
		[Token(Token = "0x6000A5A")]
		 get { } //Length: 76
	}

	[Token(Token = "0x170000CC")]
	public override bool IsGenericParameter
	{
		[Address(RVA = "0x12B14D4", Offset = "0x12B14D4", Length = "0x8")]
		[Token(Token = "0x6000A59")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CE")]
	public override bool IsGenericType
	{
		[Address(RVA = "0x12B1528", Offset = "0x12B1528", Length = "0x8")]
		[Token(Token = "0x6000A5B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CF")]
	public override bool IsGenericTypeDefinition
	{
		[Address(RVA = "0x12B1530", Offset = "0x12B1530", Length = "0x8")]
		[Token(Token = "0x6000A5C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000EB")]
	public override bool IsInterface
	{
		[Address(RVA = "0x12B0C20", Offset = "0x12B0C20", Length = "0xC4")]
		[Token(Token = "0x6000ABC")]
		 get { } //Length: 196
	}

	[Token(Token = "0x170000E3")]
	public override bool IsMarshalByRef
	{
		[Address(RVA = "0x12B1A7C", Offset = "0x12B1A7C", Length = "0x10")]
		[Token(Token = "0x6000A79")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000C3")]
	public bool IsNested
	{
		[Address(RVA = "0x12B0990", Offset = "0x12B0990", Length = "0x40")]
		[Token(Token = "0x6000A4D")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170000DA")]
	public override bool IsNestedAssembly
	{
		[Address(RVA = "0x12B1910", Offset = "0x12B1910", Length = "0x28")]
		[Token(Token = "0x6000A6E")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000DB")]
	public override bool IsNestedPublic
	{
		[Address(RVA = "0x12B0968", Offset = "0x12B0968", Length = "0x28")]
		[Token(Token = "0x6000A6F")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000DC")]
	public override bool IsNotPublic
	{
		[Address(RVA = "0x12B1938", Offset = "0x12B1938", Length = "0x24")]
		[Token(Token = "0x6000A70")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170000CA")]
	public override bool IsPointer
	{
		[Address(RVA = "0x12B144C", Offset = "0x12B144C", Length = "0x10")]
		[Token(Token = "0x6000A56")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000E4")]
	public override bool IsPrimitive
	{
		[Address(RVA = "0x12B1B08", Offset = "0x12B1B08", Length = "0x10")]
		[Token(Token = "0x6000A7B")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000DD")]
	public override bool IsPublic
	{
		[Address(RVA = "0x12B09D0", Offset = "0x12B09D0", Length = "0x28")]
		[Token(Token = "0x6000A71")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000D8")]
	public override bool IsSealed
	{
		[Address(RVA = "0x12B1898", Offset = "0x12B1898", Length = "0x20")]
		[Token(Token = "0x6000A6C")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000BA")]
	public override bool IsSerializable
	{
		[Address(RVA = "0x12B04EC", Offset = "0x12B04EC", Length = "0x124")]
		[Token(Token = "0x6000A3B")]
		 get { } //Length: 292
	}

	[Token(Token = "0x170000E6")]
	public override bool IsSignatureType
	{
		[Address(RVA = "0x12B1B6C", Offset = "0x12B1B6C", Length = "0x8")]
		[Token(Token = "0x6000A7F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000EA")]
	internal override bool IsSzArray
	{
		[Address(RVA = "0x12B28E8", Offset = "0x12B28E8", Length = "0x8")]
		[Token(Token = "0x6000AB9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000D0")]
	public override bool IsSZArray
	{
		[Address(RVA = "0x12B1538", Offset = "0x12B1538", Length = "0x24")]
		[Token(Token = "0x6000A5D")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170000E5")]
	public override bool IsValueType
	{
		[Address(RVA = "0x12B1900", Offset = "0x12B1900", Length = "0x10")]
		[Token(Token = "0x6000A7D")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000D1")]
	public override bool IsVariableBoundArray
	{
		[Address(RVA = "0x12B155C", Offset = "0x12B155C", Length = "0x48")]
		[Token(Token = "0x6000A5E")]
		 get { } //Length: 72
	}

	[Token(Token = "0x170000BC")]
	public bool IsVisible
	{
		[Address(RVA = "0x12B0808", Offset = "0x12B0808", Length = "0x160")]
		[Token(Token = "0x6000A3E")]
		 get { } //Length: 352
	}

	[Token(Token = "0x170000BD")]
	public virtual MemberTypes MemberType
	{
		[Address(RVA = "0x12B1404", Offset = "0x12B1404", Length = "0x8")]
		[Token(Token = "0x6000A46")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C2")]
	public abstract Module Module
	{
		[Token(Token = "0x6000A4C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000EE")]
	internal string NameOrDefault
	{
		[Address(RVA = "0x12B2C34", Offset = "0x12B2C34", Length = "0x70")]
		[Token(Token = "0x6000AC7")]
		internal get { } //Length: 112
	}

	[Token(Token = "0x170000BE")]
	public abstract string Namespace
	{
		[Token(Token = "0x6000A48")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000C6")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x12B1424", Offset = "0x12B1424", Length = "0x8")]
		[Token(Token = "0x6000A50")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000E7")]
	public override RuntimeTypeHandle TypeHandle
	{
		[Address(RVA = "0x12B2160", Offset = "0x12B2160", Length = "0x38")]
		[Token(Token = "0x6000AA1")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170000C7")]
	public abstract Type UnderlyingSystemType
	{
		[Token(Token = "0x6000A51")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x12B2CA4", Offset = "0x12B2CA4", Length = "0x1CC")]
	[Token(Token = "0x6000AC8")]
	private static Type() { }

	[Address(RVA = "0x12B13FC", Offset = "0x12B13FC", Length = "0x8")]
	[Token(Token = "0x6000A45")]
	protected Type() { }

	[Address(RVA = "0x12AFC0C", Offset = "0x12AFC0C", Length = "0x140")]
	[Token(Token = "0x6000A39")]
	private static int BinarySearch(Array array, object value) { }

	[Address(RVA = "0x12B2704", Offset = "0x12B2704", Length = "0x58")]
	[Token(Token = "0x6000AB3")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x12B27A4", Offset = "0x12B27A4", Length = "0x7C")]
	[Token(Token = "0x6000AB5")]
	public override bool Equals(Type o) { }

	[Address(RVA = "0x12B0E04", Offset = "0x12B0E04", Length = "0x334")]
	[Token(Token = "0x6000A42")]
	private static bool FilterAttributeImpl(MemberInfo m, object filterCriteria) { }

	[Address(RVA = "0x12B1290", Offset = "0x12B1290", Length = "0x16C")]
	[Token(Token = "0x6000A44")]
	private static bool FilterNameIgnoreCaseImpl(MemberInfo m, object filterCriteria) { }

	[Address(RVA = "0x12B1138", Offset = "0x12B1138", Length = "0x158")]
	[Token(Token = "0x6000A43")]
	private static bool FilterNameImpl(MemberInfo m, object filterCriteria) { }

	[Address(RVA = "0x12B2904", Offset = "0x12B2904", Length = "0x38")]
	[Token(Token = "0x6000ABB")]
	internal override string FormatTypeName(bool serialization) { }

	[Address(RVA = "0x12B28F0", Offset = "0x12B28F0", Length = "0x14")]
	[Token(Token = "0x6000ABA")]
	internal string FormatTypeName() { }

	[Token(Token = "0x6000A4B")]
	public abstract Assembly get_Assembly() { }

	[Token(Token = "0x6000A49")]
	public abstract string get_AssemblyQualifiedName() { }

	[Address(RVA = "0x12B1868", Offset = "0x12B1868", Length = "0x10")]
	[Token(Token = "0x6000A69")]
	public override TypeAttributes get_Attributes() { }

	[Token(Token = "0x6000AA5")]
	public abstract Type get_BaseType() { }

	[Address(RVA = "0x12B06A8", Offset = "0x12B06A8", Length = "0x100")]
	[Token(Token = "0x6000A3C")]
	public override bool get_ContainsGenericParameters() { }

	[Address(RVA = "0x12B141C", Offset = "0x12B141C", Length = "0x8")]
	[Token(Token = "0x6000A4F")]
	public override MethodBase get_DeclaringMethod() { }

	[Address(RVA = "0x12B1414", Offset = "0x12B1414", Length = "0x8")]
	[Token(Token = "0x6000A4E")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x12B2820", Offset = "0x12B2820", Length = "0xC4")]
	[Token(Token = "0x6000AB6")]
	public static Binder get_DefaultBinder() { }

	[Token(Token = "0x6000A4A")]
	public abstract string get_FullName() { }

	[Address(RVA = "0x12B2AE8", Offset = "0x12B2AE8", Length = "0x120")]
	[Token(Token = "0x6000AC3")]
	internal string get_FullNameOrDefault() { }

	[Address(RVA = "0x12B17B8", Offset = "0x12B17B8", Length = "0x38")]
	[Token(Token = "0x6000A67")]
	public override GenericParameterAttributes get_GenericParameterAttributes() { }

	[Address(RVA = "0x12B176C", Offset = "0x12B176C", Length = "0x4C")]
	[Token(Token = "0x6000A66")]
	public override int get_GenericParameterPosition() { }

	[Address(RVA = "0x12B163C", Offset = "0x12B163C", Length = "0xE4")]
	[Token(Token = "0x6000A64")]
	public override Type[] get_GenericTypeArguments() { }

	[Address(RVA = "0x12B07A8", Offset = "0x12B07A8", Length = "0x10")]
	[Token(Token = "0x6000A5F")]
	public override bool get_HasElementType() { }

	[Address(RVA = "0x12B2C08", Offset = "0x12B2C08", Length = "0x20")]
	[Token(Token = "0x6000AC6")]
	internal string get_InternalNameIfAvailable() { }

	[Address(RVA = "0x12B1878", Offset = "0x12B1878", Length = "0x20")]
	[Token(Token = "0x6000A6B")]
	public override bool get_IsAbstract() { }

	[Address(RVA = "0x12B142C", Offset = "0x12B142C", Length = "0x10")]
	[Token(Token = "0x6000A52")]
	public override bool get_IsArray() { }

	[Address(RVA = "0x12B143C", Offset = "0x12B143C", Length = "0x10")]
	[Token(Token = "0x6000A54")]
	public override bool get_IsByRef() { }

	[Address(RVA = "0x12B18B8", Offset = "0x12B18B8", Length = "0x48")]
	[Token(Token = "0x6000A6D")]
	public override bool get_IsClass() { }

	[Address(RVA = "0x12B1A20", Offset = "0x12B1A20", Length = "0x8")]
	[Token(Token = "0x6000A77")]
	public override bool get_IsCollectible() { }

	[Address(RVA = "0x12B1984", Offset = "0x12B1984", Length = "0x10")]
	[Token(Token = "0x6000A73")]
	public override bool get_IsCOMObject() { }

	[Address(RVA = "0x12B145C", Offset = "0x12B145C", Length = "0x24")]
	[Token(Token = "0x6000A58")]
	public override bool get_IsConstructedGenericType() { }

	[Address(RVA = "0x12B1994", Offset = "0x12B1994", Length = "0x10")]
	[Token(Token = "0x6000A75")]
	public override bool get_IsContextful() { }

	[Address(RVA = "0x12B1A28", Offset = "0x12B1A28", Length = "0x54")]
	[Token(Token = "0x6000A78")]
	public override bool get_IsEnum() { }

	[Address(RVA = "0x12B195C", Offset = "0x12B195C", Length = "0x28")]
	[Token(Token = "0x6000A72")]
	public override bool get_IsExplicitLayout() { }

	[Address(RVA = "0x12B14DC", Offset = "0x12B14DC", Length = "0x4C")]
	[Token(Token = "0x6000A5A")]
	public override bool get_IsGenericMethodParameter() { }

	[Address(RVA = "0x12B14D4", Offset = "0x12B14D4", Length = "0x8")]
	[Token(Token = "0x6000A59")]
	public override bool get_IsGenericParameter() { }

	[Address(RVA = "0x12B1528", Offset = "0x12B1528", Length = "0x8")]
	[Token(Token = "0x6000A5B")]
	public override bool get_IsGenericType() { }

	[Address(RVA = "0x12B1530", Offset = "0x12B1530", Length = "0x8")]
	[Token(Token = "0x6000A5C")]
	public override bool get_IsGenericTypeDefinition() { }

	[Address(RVA = "0x12B0C20", Offset = "0x12B0C20", Length = "0xC4")]
	[Token(Token = "0x6000ABC")]
	public override bool get_IsInterface() { }

	[Address(RVA = "0x12B1A7C", Offset = "0x12B1A7C", Length = "0x10")]
	[Token(Token = "0x6000A79")]
	public override bool get_IsMarshalByRef() { }

	[Address(RVA = "0x12B0990", Offset = "0x12B0990", Length = "0x40")]
	[Token(Token = "0x6000A4D")]
	public bool get_IsNested() { }

	[Address(RVA = "0x12B1910", Offset = "0x12B1910", Length = "0x28")]
	[Token(Token = "0x6000A6E")]
	public override bool get_IsNestedAssembly() { }

	[Address(RVA = "0x12B0968", Offset = "0x12B0968", Length = "0x28")]
	[Token(Token = "0x6000A6F")]
	public override bool get_IsNestedPublic() { }

	[Address(RVA = "0x12B1938", Offset = "0x12B1938", Length = "0x24")]
	[Token(Token = "0x6000A70")]
	public override bool get_IsNotPublic() { }

	[Address(RVA = "0x12B144C", Offset = "0x12B144C", Length = "0x10")]
	[Token(Token = "0x6000A56")]
	public override bool get_IsPointer() { }

	[Address(RVA = "0x12B1B08", Offset = "0x12B1B08", Length = "0x10")]
	[Token(Token = "0x6000A7B")]
	public override bool get_IsPrimitive() { }

	[Address(RVA = "0x12B09D0", Offset = "0x12B09D0", Length = "0x28")]
	[Token(Token = "0x6000A71")]
	public override bool get_IsPublic() { }

	[Address(RVA = "0x12B1898", Offset = "0x12B1898", Length = "0x20")]
	[Token(Token = "0x6000A6C")]
	public override bool get_IsSealed() { }

	[Address(RVA = "0x12B04EC", Offset = "0x12B04EC", Length = "0x124")]
	[Token(Token = "0x6000A3B")]
	public override bool get_IsSerializable() { }

	[Address(RVA = "0x12B1B6C", Offset = "0x12B1B6C", Length = "0x8")]
	[Token(Token = "0x6000A7F")]
	public override bool get_IsSignatureType() { }

	[Address(RVA = "0x12B28E8", Offset = "0x12B28E8", Length = "0x8")]
	[Token(Token = "0x6000AB9")]
	internal override bool get_IsSzArray() { }

	[Address(RVA = "0x12B1538", Offset = "0x12B1538", Length = "0x24")]
	[Token(Token = "0x6000A5D")]
	public override bool get_IsSZArray() { }

	[Address(RVA = "0x12B1900", Offset = "0x12B1900", Length = "0x10")]
	[Token(Token = "0x6000A7D")]
	public override bool get_IsValueType() { }

	[Address(RVA = "0x12B155C", Offset = "0x12B155C", Length = "0x48")]
	[Token(Token = "0x6000A5E")]
	public override bool get_IsVariableBoundArray() { }

	[Address(RVA = "0x12B0808", Offset = "0x12B0808", Length = "0x160")]
	[Token(Token = "0x6000A3E")]
	public bool get_IsVisible() { }

	[Address(RVA = "0x12B1404", Offset = "0x12B1404", Length = "0x8")]
	[Token(Token = "0x6000A46")]
	public virtual MemberTypes get_MemberType() { }

	[Token(Token = "0x6000A4C")]
	public abstract Module get_Module() { }

	[Address(RVA = "0x12B2C34", Offset = "0x12B2C34", Length = "0x70")]
	[Token(Token = "0x6000AC7")]
	internal string get_NameOrDefault() { }

	[Token(Token = "0x6000A48")]
	public abstract string get_Namespace() { }

	[Address(RVA = "0x12B1424", Offset = "0x12B1424", Length = "0x8")]
	[Token(Token = "0x6000A50")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x12B2160", Offset = "0x12B2160", Length = "0x38")]
	[Token(Token = "0x6000AA1")]
	public override RuntimeTypeHandle get_TypeHandle() { }

	[Token(Token = "0x6000A51")]
	public abstract Type get_UnderlyingSystemType() { }

	[Address(RVA = "0x12B15A4", Offset = "0x12B15A4", Length = "0x4C")]
	[Token(Token = "0x6000A62")]
	public override int GetArrayRank() { }

	[Token(Token = "0x6000A6A")]
	protected abstract TypeAttributes GetAttributeFlagsImpl() { }

	[Address(RVA = "0x12B1B9C", Offset = "0x12B1B9C", Length = "0x10C")]
	[ComVisible(True)]
	[Token(Token = "0x6000A82")]
	public override ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12B1B8C", Offset = "0x12B1B8C", Length = "0x10")]
	[ComVisible(True)]
	[Token(Token = "0x6000A81")]
	public override ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12B1B74", Offset = "0x12B1B74", Length = "0x18")]
	[ComVisible(True)]
	[Token(Token = "0x6000A80")]
	public override ConstructorInfo GetConstructor(Type[] types) { }

	[Token(Token = "0x6000A83")]
	protected abstract ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisible(True)]
	[Token(Token = "0x6000A85")]
	public abstract ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	[Address(RVA = "0x12B1CA8", Offset = "0x12B1CA8", Length = "0x14")]
	[ComVisible(True)]
	[Token(Token = "0x6000A84")]
	public override ConstructorInfo[] GetConstructors() { }

	[Token(Token = "0x6000A61")]
	public abstract Type GetElementType() { }

	[Address(RVA = "0x12AFFBC", Offset = "0x12AFFBC", Length = "0x36C")]
	[Token(Token = "0x6000A38")]
	private void GetEnumData(out String[] enumNames, out Array enumValues) { }

	[Address(RVA = "0x12AFD4C", Offset = "0x12AFD4C", Length = "0x1CC")]
	[Token(Token = "0x6000A35")]
	public override string GetEnumName(object value) { }

	[Address(RVA = "0x12AFF18", Offset = "0x12AFF18", Length = "0xA4")]
	[Token(Token = "0x6000A36")]
	public override String[] GetEnumNames() { }

	[Address(RVA = "0x12AFBE8", Offset = "0x12AFBE8", Length = "0x24")]
	[Token(Token = "0x6000A37")]
	private Array GetEnumRawConstantValues() { }

	[Address(RVA = "0x12B23A0", Offset = "0x12B23A0", Length = "0xE8")]
	[Token(Token = "0x6000AAA")]
	public override Type GetEnumUnderlyingType() { }

	[Address(RVA = "0x12B2488", Offset = "0x12B2488", Length = "0x84")]
	[Token(Token = "0x6000AAB")]
	public override Array GetEnumValues() { }

	[Address(RVA = "0x12B1CBC", Offset = "0x12B1CBC", Length = "0x14")]
	[Token(Token = "0x6000A86")]
	public override EventInfo GetEvent(string name) { }

	[Token(Token = "0x6000A87")]
	public abstract EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x12B1CD0", Offset = "0x12B1CD0", Length = "0x14")]
	[Token(Token = "0x6000A88")]
	public override FieldInfo GetField(string name) { }

	[Token(Token = "0x6000A89")]
	public abstract FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	[Token(Token = "0x6000A8A")]
	public abstract FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	[Address(RVA = "0x12B1720", Offset = "0x12B1720", Length = "0x4C")]
	[Token(Token = "0x6000A65")]
	public override Type[] GetGenericArguments() { }

	[Address(RVA = "0x12B17F0", Offset = "0x12B17F0", Length = "0x78")]
	[Token(Token = "0x6000A68")]
	public override Type[] GetGenericParameterConstraints() { }

	[Address(RVA = "0x12B15F0", Offset = "0x12B15F0", Length = "0x4C")]
	[Token(Token = "0x6000A63")]
	public override Type GetGenericTypeDefinition() { }

	[Address(RVA = "0x12B275C", Offset = "0x12B275C", Length = "0x48")]
	[Token(Token = "0x6000AB4")]
	public virtual int GetHashCode() { }

	[Token(Token = "0x6000AA7")]
	public abstract Type[] GetInterfaces() { }

	[Address(RVA = "0x12B1CF8", Offset = "0x12B1CF8", Length = "0x18")]
	[Token(Token = "0x6000A8C")]
	public override MemberInfo[] GetMember(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x12B1D10", Offset = "0x12B1D10", Length = "0x4C")]
	[Token(Token = "0x6000A8D")]
	public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	[Address(RVA = "0x12B1CE4", Offset = "0x12B1CE4", Length = "0x14")]
	[Token(Token = "0x6000A8B")]
	public override MemberInfo[] GetMember(string name) { }

	[Token(Token = "0x6000A8E")]
	public abstract MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	[Address(RVA = "0x12B1E14", Offset = "0x12B1E14", Length = "0x138")]
	[Token(Token = "0x6000A94")]
	public override MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12B1E04", Offset = "0x12B1E04", Length = "0x10")]
	[Token(Token = "0x6000A93")]
	public override MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12B1DEC", Offset = "0x12B1DEC", Length = "0x18")]
	[Token(Token = "0x6000A92")]
	public override MethodInfo GetMethod(string name, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12B1DD4", Offset = "0x12B1DD4", Length = "0x18")]
	[Token(Token = "0x6000A91")]
	public override MethodInfo GetMethod(string name, Type[] types) { }

	[Address(RVA = "0x12B1D64", Offset = "0x12B1D64", Length = "0x70")]
	[Token(Token = "0x6000A90")]
	public override MethodInfo GetMethod(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x12B1D5C", Offset = "0x12B1D5C", Length = "0x8")]
	[Token(Token = "0x6000A8F")]
	public override MethodInfo GetMethod(string name) { }

	[Token(Token = "0x6000A95")]
	protected abstract MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12B1F4C", Offset = "0x12B1F4C", Length = "0x14")]
	[Token(Token = "0x6000A96")]
	public override MethodInfo[] GetMethods() { }

	[Token(Token = "0x6000A97")]
	public abstract MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	[Token(Token = "0x6000A98")]
	public abstract Type GetNestedType(string name, BindingFlags bindingAttr) { }

	[Token(Token = "0x6000AA0")]
	public abstract PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	[Address(RVA = "0x12B20D8", Offset = "0x12B20D8", Length = "0x88")]
	[Token(Token = "0x6000A9E")]
	public override PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12B20C0", Offset = "0x12B20C0", Length = "0x18")]
	[Token(Token = "0x6000A9D")]
	public override PropertyInfo GetProperty(string name, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12B20A8", Offset = "0x12B20A8", Length = "0x18")]
	[Token(Token = "0x6000A9C")]
	public override PropertyInfo GetProperty(string name, Type returnType, Type[] types) { }

	[Address(RVA = "0x12B1FD8", Offset = "0x12B1FD8", Length = "0xD0")]
	[Token(Token = "0x6000A9B")]
	public override PropertyInfo GetProperty(string name, Type returnType) { }

	[Address(RVA = "0x12B1F60", Offset = "0x12B1F60", Length = "0x8")]
	[Token(Token = "0x6000A99")]
	public override PropertyInfo GetProperty(string name) { }

	[Address(RVA = "0x12B1F68", Offset = "0x12B1F68", Length = "0x70")]
	[Token(Token = "0x6000A9A")]
	public override PropertyInfo GetProperty(string name, BindingFlags bindingAttr) { }

	[Token(Token = "0x6000A9F")]
	protected abstract PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12B07B8", Offset = "0x12B07B8", Length = "0x50")]
	[Token(Token = "0x6000A3D")]
	internal Type GetRootElementType() { }

	[Address(RVA = "0x12B140C", Offset = "0x12B140C", Length = "0x8")]
	[Token(Token = "0x6000A47")]
	public override Type GetType() { }

	[Address(RVA = "0x12B293C", Offset = "0x12B293C", Length = "0x8C")]
	[Token(Token = "0x6000ABD")]
	public static Type GetType(string typeName, bool throwOnError, bool ignoreCase) { }

	[Address(RVA = "0x12B29C8", Offset = "0x12B29C8", Length = "0x80")]
	[Token(Token = "0x6000ABE")]
	public static Type GetType(string typeName, bool throwOnError) { }

	[Address(RVA = "0x12B2AC4", Offset = "0x12B2AC4", Length = "0x24")]
	[Token(Token = "0x6000AC0")]
	public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, String, Boolean, Type> typeResolver, bool throwOnError) { }

	[Address(RVA = "0x12B2A48", Offset = "0x12B2A48", Length = "0x7C")]
	[Token(Token = "0x6000ABF")]
	public static Type GetType(string typeName) { }

	[Address(RVA = "0x12B2210", Offset = "0x12B2210", Length = "0x50")]
	[Token(Token = "0x6000AA3")]
	public static TypeCode GetTypeCode(Type type) { }

	[Address(RVA = "0x12B2260", Offset = "0x12B2260", Length = "0xC4")]
	[Token(Token = "0x6000AA4")]
	protected override TypeCode GetTypeCodeImpl() { }

	[Address(RVA = "0x12A6C78", Offset = "0x12A6C78", Length = "0x34")]
	[Token(Token = "0x6000AB7")]
	public static Type GetTypeFromHandle(RuntimeTypeHandle handle) { }

	[Address(RVA = "0x12B2198", Offset = "0x12B2198", Length = "0x78")]
	[Token(Token = "0x6000AA2")]
	public static RuntimeTypeHandle GetTypeHandle(object o) { }

	[Token(Token = "0x6000A60")]
	protected abstract bool HasElementTypeImpl() { }

	[Address(RVA = "0x12B0CE4", Offset = "0x12B0CE4", Length = "0x120")]
	[Token(Token = "0x6000A41")]
	internal bool ImplementInterface(Type ifaceType) { }

	[Address(RVA = "0x12B28E4", Offset = "0x12B28E4", Length = "0x4")]
	[Token(Token = "0x6000AB8")]
	private static Type internal_from_handle(IntPtr handle) { }

	[Address(RVA = "0x12B2C28", Offset = "0x12B2C28", Length = "0xC")]
	[Token(Token = "0x6000AC5")]
	internal override string InternalGetNameIfAvailable(ref Type rootCauseForFailure) { }

	[Token(Token = "0x6000AA6")]
	public abstract object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, Object[] args, ParameterModifier[] modifiers, CultureInfo culture, String[] namedParameters) { }

	[Token(Token = "0x6000A53")]
	protected abstract bool IsArrayImpl() { }

	[Address(RVA = "0x12B0A98", Offset = "0x12B0A98", Length = "0x188")]
	[Token(Token = "0x6000A40")]
	public override bool IsAssignableFrom(Type c) { }

	[Token(Token = "0x6000A55")]
	protected abstract bool IsByRefImpl() { }

	[Token(Token = "0x6000A74")]
	protected abstract bool IsCOMObjectImpl() { }

	[Address(RVA = "0x12B19A4", Offset = "0x12B19A4", Length = "0x7C")]
	[Token(Token = "0x6000A76")]
	protected override bool IsContextfulImpl() { }

	[Address(RVA = "0x12AF6E4", Offset = "0x12AF6E4", Length = "0x364")]
	[Token(Token = "0x6000A34")]
	public override bool IsEnumDefined(object value) { }

	[Address(RVA = "0x12B2360", Offset = "0x12B2360", Length = "0x40")]
	[Token(Token = "0x6000AA9")]
	public override bool IsEquivalentTo(Type other) { }

	[Address(RVA = "0x12B2324", Offset = "0x12B2324", Length = "0x3C")]
	[Token(Token = "0x6000AA8")]
	public override bool IsInstanceOfType(object o) { }

	[Address(RVA = "0x12AFA54", Offset = "0x12AFA54", Length = "0x194")]
	[Token(Token = "0x6000A3A")]
	internal static bool IsIntegerType(Type t) { }

	[Address(RVA = "0x12B1A8C", Offset = "0x12B1A8C", Length = "0x7C")]
	[Token(Token = "0x6000A7A")]
	protected override bool IsMarshalByRefImpl() { }

	[Token(Token = "0x6000A57")]
	protected abstract bool IsPointerImpl() { }

	[Token(Token = "0x6000A7C")]
	protected abstract bool IsPrimitiveImpl() { }

	[Address(RVA = "0x12B0610", Offset = "0x12B0610", Length = "0x8C")]
	[Token(Token = "0x6000AC4")]
	internal bool IsRuntimeImplemented() { }

	[Address(RVA = "0x12B09F8", Offset = "0x12B09F8", Length = "0xA0")]
	[ComVisible(True)]
	[Token(Token = "0x6000A3F")]
	public override bool IsSubclassOf(Type c) { }

	[Address(RVA = "0x12B1B18", Offset = "0x12B1B18", Length = "0x54")]
	[Token(Token = "0x6000A7E")]
	protected override bool IsValueTypeImpl() { }

	[Address(RVA = "0x12B250C", Offset = "0x12B250C", Length = "0x38")]
	[Token(Token = "0x6000AAC")]
	public override Type MakeArrayType() { }

	[Address(RVA = "0x12B2544", Offset = "0x12B2544", Length = "0x38")]
	[Token(Token = "0x6000AAD")]
	public override Type MakeArrayType(int rank) { }

	[Address(RVA = "0x12B257C", Offset = "0x12B257C", Length = "0x38")]
	[Token(Token = "0x6000AAE")]
	public override Type MakeByRefType() { }

	[Address(RVA = "0x12B2638", Offset = "0x12B2638", Length = "0x6C")]
	[Token(Token = "0x6000AB1")]
	public static Type MakeGenericSignatureType(Type genericTypeDefinition, Type[] typeArguments) { }

	[Address(RVA = "0x12B25B4", Offset = "0x12B25B4", Length = "0x4C")]
	[Token(Token = "0x6000AAF")]
	public override Type MakeGenericType(Type[] typeArguments) { }

	[Address(RVA = "0x12B2600", Offset = "0x12B2600", Length = "0x38")]
	[Token(Token = "0x6000AB0")]
	public override Type MakePointerType() { }

	[Address(RVA = "0x12AFA48", Offset = "0x12AFA48", Length = "0xC")]
	[Token(Token = "0x6000AC1")]
	public static bool op_Equality(Type left, Type right) { }

	[Address(RVA = "0x12B069C", Offset = "0x12B069C", Length = "0xC")]
	[Token(Token = "0x6000AC2")]
	public static bool op_Inequality(Type left, Type right) { }

	[Address(RVA = "0x12B26A4", Offset = "0x12B26A4", Length = "0x60")]
	[Token(Token = "0x6000AB2")]
	public virtual string ToString() { }

}

