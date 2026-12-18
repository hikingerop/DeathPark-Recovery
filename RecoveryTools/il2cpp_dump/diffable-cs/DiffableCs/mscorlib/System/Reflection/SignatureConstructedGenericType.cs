namespace System.Reflection;

[Token(Token = "0x20004CE")]
internal sealed class SignatureConstructedGenericType : SignatureType
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001303")]
	private readonly Type _genericTypeDefinition; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001304")]
	private readonly Type[] _genericTypeArguments; //Field offset: 0x20

	[Token(Token = "0x1700045E")]
	public virtual bool ContainsGenericParameters
	{
		[Address(RVA = "0x11E7750", Offset = "0x11E7750", Length = "0x74")]
		[Token(Token = "0x600221F")]
		 get { } //Length: 116
	}

	[Token(Token = "0x1700045F")]
	internal virtual SignatureType ElementType
	{
		[Address(RVA = "0x11E77C4", Offset = "0x11E77C4", Length = "0x8")]
		[Token(Token = "0x6002220")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000461")]
	public virtual int GenericParameterPosition
	{
		[Address(RVA = "0x11E78A8", Offset = "0x11E78A8", Length = "0x4C")]
		[Token(Token = "0x6002225")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000460")]
	public virtual Type[] GenericTypeArguments
	{
		[Address(RVA = "0x11E7830", Offset = "0x11E7830", Length = "0x78")]
		[Token(Token = "0x6002224")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700045B")]
	public virtual bool IsConstructedGenericType
	{
		[Address(RVA = "0x11E7738", Offset = "0x11E7738", Length = "0x8")]
		[Token(Token = "0x600221C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700045D")]
	public virtual bool IsGenericMethodParameter
	{
		[Address(RVA = "0x11E7748", Offset = "0x11E7748", Length = "0x8")]
		[Token(Token = "0x600221E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700045C")]
	public virtual bool IsGenericParameter
	{
		[Address(RVA = "0x11E7740", Offset = "0x11E7740", Length = "0x8")]
		[Token(Token = "0x600221D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000458")]
	public virtual bool IsGenericTypeDefinition
	{
		[Address(RVA = "0x11E7700", Offset = "0x11E7700", Length = "0x8")]
		[Token(Token = "0x6002215")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000459")]
	public virtual bool IsSZArray
	{
		[Address(RVA = "0x11E7728", Offset = "0x11E7728", Length = "0x8")]
		[Token(Token = "0x600221A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700045A")]
	public virtual bool IsVariableBoundArray
	{
		[Address(RVA = "0x11E7730", Offset = "0x11E7730", Length = "0x8")]
		[Token(Token = "0x600221B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000462")]
	public virtual string Name
	{
		[Address(RVA = "0x11E78F4", Offset = "0x11E78F4", Length = "0x1C")]
		[Token(Token = "0x6002226")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000463")]
	public virtual string Namespace
	{
		[Address(RVA = "0x11E7910", Offset = "0x11E7910", Length = "0x20")]
		[Token(Token = "0x6002227")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x11E753C", Offset = "0x11E753C", Length = "0x190")]
	[Token(Token = "0x6002214")]
	internal SignatureConstructedGenericType(Type genericTypeDefinition, Type[] typeArguments) { }

	[Address(RVA = "0x11E7750", Offset = "0x11E7750", Length = "0x74")]
	[Token(Token = "0x600221F")]
	public virtual bool get_ContainsGenericParameters() { }

	[Address(RVA = "0x11E77C4", Offset = "0x11E77C4", Length = "0x8")]
	[Token(Token = "0x6002220")]
	internal virtual SignatureType get_ElementType() { }

	[Address(RVA = "0x11E78A8", Offset = "0x11E78A8", Length = "0x4C")]
	[Token(Token = "0x6002225")]
	public virtual int get_GenericParameterPosition() { }

	[Address(RVA = "0x11E7830", Offset = "0x11E7830", Length = "0x78")]
	[Token(Token = "0x6002224")]
	public virtual Type[] get_GenericTypeArguments() { }

	[Address(RVA = "0x11E7738", Offset = "0x11E7738", Length = "0x8")]
	[Token(Token = "0x600221C")]
	public virtual bool get_IsConstructedGenericType() { }

	[Address(RVA = "0x11E7748", Offset = "0x11E7748", Length = "0x8")]
	[Token(Token = "0x600221E")]
	public virtual bool get_IsGenericMethodParameter() { }

	[Address(RVA = "0x11E7740", Offset = "0x11E7740", Length = "0x8")]
	[Token(Token = "0x600221D")]
	public virtual bool get_IsGenericParameter() { }

	[Address(RVA = "0x11E7700", Offset = "0x11E7700", Length = "0x8")]
	[Token(Token = "0x6002215")]
	public virtual bool get_IsGenericTypeDefinition() { }

	[Address(RVA = "0x11E7728", Offset = "0x11E7728", Length = "0x8")]
	[Token(Token = "0x600221A")]
	public virtual bool get_IsSZArray() { }

	[Address(RVA = "0x11E7730", Offset = "0x11E7730", Length = "0x8")]
	[Token(Token = "0x600221B")]
	public virtual bool get_IsVariableBoundArray() { }

	[Address(RVA = "0x11E78F4", Offset = "0x11E78F4", Length = "0x1C")]
	[Token(Token = "0x6002226")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11E7910", Offset = "0x11E7910", Length = "0x20")]
	[Token(Token = "0x6002227")]
	public virtual string get_Namespace() { }

	[Address(RVA = "0x11E77CC", Offset = "0x11E77CC", Length = "0x4C")]
	[Token(Token = "0x6002221")]
	public virtual int GetArrayRank() { }

	[Address(RVA = "0x11E7820", Offset = "0x11E7820", Length = "0x10")]
	[Token(Token = "0x6002223")]
	public virtual Type[] GetGenericArguments() { }

	[Address(RVA = "0x11E7818", Offset = "0x11E7818", Length = "0x8")]
	[Token(Token = "0x6002222")]
	public virtual Type GetGenericTypeDefinition() { }

	[Address(RVA = "0x11E7708", Offset = "0x11E7708", Length = "0x8")]
	[Token(Token = "0x6002216")]
	protected virtual bool HasElementTypeImpl() { }

	[Address(RVA = "0x11E7710", Offset = "0x11E7710", Length = "0x8")]
	[Token(Token = "0x6002217")]
	protected virtual bool IsArrayImpl() { }

	[Address(RVA = "0x11E7718", Offset = "0x11E7718", Length = "0x8")]
	[Token(Token = "0x6002218")]
	protected virtual bool IsByRefImpl() { }

	[Address(RVA = "0x11E7720", Offset = "0x11E7720", Length = "0x8")]
	[Token(Token = "0x6002219")]
	protected virtual bool IsPointerImpl() { }

	[Address(RVA = "0x11E7930", Offset = "0x11E7930", Length = "0x124")]
	[Token(Token = "0x6002228")]
	public virtual string ToString() { }

}

