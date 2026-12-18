namespace System.Reflection;

[Token(Token = "0x20004CF")]
internal abstract class SignatureHasElementType : SignatureType
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001305")]
	private readonly SignatureType _elementType; //Field offset: 0x18

	[Token(Token = "0x1700046A")]
	public virtual bool ContainsGenericParameters
	{
		[Address(RVA = "0x11E7A7C", Offset = "0x11E7A7C", Length = "0x20")]
		[Token(Token = "0x6002234")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700046B")]
	internal virtual SignatureType ElementType
	{
		[Address(RVA = "0x11E7A9C", Offset = "0x11E7A9C", Length = "0x8")]
		[Token(Token = "0x6002235")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700046D")]
	public virtual int GenericParameterPosition
	{
		[Address(RVA = "0x11E7C18", Offset = "0x11E7C18", Length = "0x4C")]
		[Token(Token = "0x600223A")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700046C")]
	public virtual Type[] GenericTypeArguments
	{
		[Address(RVA = "0x11E7B84", Offset = "0x11E7B84", Length = "0x94")]
		[Token(Token = "0x6002239")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000467")]
	public virtual bool IsConstructedGenericType
	{
		[Address(RVA = "0x11E7A64", Offset = "0x11E7A64", Length = "0x8")]
		[Token(Token = "0x6002231")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000469")]
	public virtual bool IsGenericMethodParameter
	{
		[Address(RVA = "0x11E7A74", Offset = "0x11E7A74", Length = "0x8")]
		[Token(Token = "0x6002233")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000468")]
	public virtual bool IsGenericParameter
	{
		[Address(RVA = "0x11E7A6C", Offset = "0x11E7A6C", Length = "0x8")]
		[Token(Token = "0x6002232")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000464")]
	public virtual bool IsGenericTypeDefinition
	{
		[Address(RVA = "0x11E7A54", Offset = "0x11E7A54", Length = "0x8")]
		[Token(Token = "0x600222A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000465")]
	public abstract bool IsSZArray
	{
		[Token(Token = "0x600222F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000466")]
	public abstract bool IsVariableBoundArray
	{
		[Token(Token = "0x6002230")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700046E")]
	public virtual string Name
	{
		[Address(RVA = "0x11E7C64", Offset = "0x11E7C64", Length = "0x54")]
		[Token(Token = "0x600223B")]
		 get { } //Length: 84
	}

	[Token(Token = "0x1700046F")]
	public virtual string Namespace
	{
		[Address(RVA = "0x11E7CB8", Offset = "0x11E7CB8", Length = "0x20")]
		[Token(Token = "0x600223C")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000470")]
	protected abstract string Suffix
	{
		[Token(Token = "0x600223E")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x11E7340", Offset = "0x11E7340", Length = "0x24")]
	[Token(Token = "0x6002229")]
	protected SignatureHasElementType(SignatureType elementType) { }

	[Address(RVA = "0x11E7A7C", Offset = "0x11E7A7C", Length = "0x20")]
	[Token(Token = "0x6002234")]
	public virtual bool get_ContainsGenericParameters() { }

	[Address(RVA = "0x11E7A9C", Offset = "0x11E7A9C", Length = "0x8")]
	[Token(Token = "0x6002235")]
	internal virtual SignatureType get_ElementType() { }

	[Address(RVA = "0x11E7C18", Offset = "0x11E7C18", Length = "0x4C")]
	[Token(Token = "0x600223A")]
	public virtual int get_GenericParameterPosition() { }

	[Address(RVA = "0x11E7B84", Offset = "0x11E7B84", Length = "0x94")]
	[Token(Token = "0x6002239")]
	public virtual Type[] get_GenericTypeArguments() { }

	[Address(RVA = "0x11E7A64", Offset = "0x11E7A64", Length = "0x8")]
	[Token(Token = "0x6002231")]
	public virtual bool get_IsConstructedGenericType() { }

	[Address(RVA = "0x11E7A74", Offset = "0x11E7A74", Length = "0x8")]
	[Token(Token = "0x6002233")]
	public virtual bool get_IsGenericMethodParameter() { }

	[Address(RVA = "0x11E7A6C", Offset = "0x11E7A6C", Length = "0x8")]
	[Token(Token = "0x6002232")]
	public virtual bool get_IsGenericParameter() { }

	[Address(RVA = "0x11E7A54", Offset = "0x11E7A54", Length = "0x8")]
	[Token(Token = "0x600222A")]
	public virtual bool get_IsGenericTypeDefinition() { }

	[Token(Token = "0x600222F")]
	public abstract bool get_IsSZArray() { }

	[Token(Token = "0x6002230")]
	public abstract bool get_IsVariableBoundArray() { }

	[Address(RVA = "0x11E7C64", Offset = "0x11E7C64", Length = "0x54")]
	[Token(Token = "0x600223B")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11E7CB8", Offset = "0x11E7CB8", Length = "0x20")]
	[Token(Token = "0x600223C")]
	public virtual string get_Namespace() { }

	[Token(Token = "0x600223E")]
	protected abstract string get_Suffix() { }

	[Token(Token = "0x6002236")]
	public abstract int GetArrayRank() { }

	[Address(RVA = "0x11E7AF0", Offset = "0x11E7AF0", Length = "0x94")]
	[Token(Token = "0x6002238")]
	public virtual Type[] GetGenericArguments() { }

	[Address(RVA = "0x11E7AA4", Offset = "0x11E7AA4", Length = "0x4C")]
	[Token(Token = "0x6002237")]
	public virtual Type GetGenericTypeDefinition() { }

	[Address(RVA = "0x11E7A5C", Offset = "0x11E7A5C", Length = "0x8")]
	[Token(Token = "0x600222B")]
	protected virtual bool HasElementTypeImpl() { }

	[Token(Token = "0x600222C")]
	protected abstract bool IsArrayImpl() { }

	[Token(Token = "0x600222D")]
	protected abstract bool IsByRefImpl() { }

	[Token(Token = "0x600222E")]
	protected abstract bool IsPointerImpl() { }

	[Address(RVA = "0x11E7CD8", Offset = "0x11E7CD8", Length = "0x54")]
	[Token(Token = "0x600223D")]
	public virtual string ToString() { }

}

