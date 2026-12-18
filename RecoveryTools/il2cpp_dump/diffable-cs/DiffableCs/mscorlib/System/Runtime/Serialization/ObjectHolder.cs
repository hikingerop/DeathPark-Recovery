namespace System.Runtime.Serialization;

[Token(Token = "0x20003C1")]
internal sealed class ObjectHolder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000EAC")]
	private object m_object; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000EAD")]
	internal long m_id; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000EAE")]
	private int m_missingElementsRemaining; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000EAF")]
	private int m_missingDecendents; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000EB0")]
	internal SerializationInfo m_serInfo; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000EB1")]
	internal ISerializationSurrogate m_surrogate; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000EB2")]
	internal FixupHolderList m_missingElements; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000EB3")]
	internal LongList m_dependentObjects; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000EB4")]
	internal ObjectHolder m_next; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000EB5")]
	internal int m_flags; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000EB6")]
	private bool m_markForFixupWhenAvailable; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000EB7")]
	private ValueTypeFixupInfo m_valueFixup; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000EB8")]
	private TypeLoadExceptionHolder m_typeLoad; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000EB9")]
	private bool m_reachable; //Field offset: 0x68

	[Token(Token = "0x170003B1")]
	internal bool CanObjectValueChange
	{
		[Address(RVA = "0x11BC0E0", Offset = "0x11BC0E0", Length = "0x20")]
		[Token(Token = "0x6001D65")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x170003B0")]
	internal bool CanSurrogatedObjectValueChange
	{
		[Address(RVA = "0x11BC348", Offset = "0x11BC348", Length = "0x9C")]
		[Token(Token = "0x6001D64")]
		internal get { } //Length: 156
	}

	[Token(Token = "0x170003BD")]
	internal bool CompletelyFixed
	{
		[Address(RVA = "0x11BC0C0", Offset = "0x11BC0C0", Length = "0x20")]
		[Token(Token = "0x6001D77")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x170003BE")]
	internal long ContainerID
	{
		[Address(RVA = "0x11BF4FC", Offset = "0x11BF4FC", Length = "0x18")]
		[Token(Token = "0x6001D78")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170003BA")]
	internal LongList DependentObjects
	{
		[Address(RVA = "0x11BF5E4", Offset = "0x11BF5E4", Length = "0x8")]
		[Token(Token = "0x6001D72")]
		internal get { } //Length: 8
		[Address(RVA = "0x11BF5EC", Offset = "0x11BF5EC", Length = "0x8")]
		[Token(Token = "0x6001D73")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170003B2")]
	internal int DirectlyDependentObjects
	{
		[Address(RVA = "0x11BF59C", Offset = "0x11BF59C", Length = "0x8")]
		[Token(Token = "0x6001D66")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003AE")]
	internal bool HasISerializable
	{
		[Address(RVA = "0x11BD6E4", Offset = "0x11BD6E4", Length = "0xC")]
		[Token(Token = "0x6001D62")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170003AF")]
	internal bool HasSurrogate
	{
		[Address(RVA = "0x11BC33C", Offset = "0x11BC33C", Length = "0xC")]
		[Token(Token = "0x6001D63")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170003AA")]
	internal bool IsIncompleteObjectReference
	{
		[Address(RVA = "0x11BC100", Offset = "0x11BC100", Length = "0xC")]
		[Token(Token = "0x6001D5C")]
		internal get { } //Length: 12
		[Address(RVA = "0x11BD0F0", Offset = "0x11BD0F0", Length = "0x10")]
		[Token(Token = "0x6001D5D")]
		internal set { } //Length: 16
	}

	[Token(Token = "0x170003B7")]
	internal object ObjectValue
	{
		[Address(RVA = "0x11BF5C4", Offset = "0x11BF5C4", Length = "0x8")]
		[Token(Token = "0x6001D6D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003B4")]
	internal bool Reachable
	{
		[Address(RVA = "0x11BF5A4", Offset = "0x11BF5A4", Length = "0x8")]
		[Token(Token = "0x6001D68")]
		internal get { } //Length: 8
		[Address(RVA = "0x11BF5AC", Offset = "0x11BF5AC", Length = "0x8")]
		[Token(Token = "0x6001D69")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170003AB")]
	internal bool RequiresDelayedFixup
	{
		[Address(RVA = "0x11BE2FC", Offset = "0x11BE2FC", Length = "0x10")]
		[Token(Token = "0x6001D5E")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x170003BB")]
	internal bool RequiresSerInfoFixup
	{
		[Address(RVA = "0x11BE958", Offset = "0x11BE958", Length = "0x18")]
		[Token(Token = "0x6001D74")]
		internal get { } //Length: 24
		[Address(RVA = "0x11BC814", Offset = "0x11BC814", Length = "0x20")]
		[Token(Token = "0x6001D75")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170003AC")]
	internal bool RequiresValueTypeFixup
	{
		[Address(RVA = "0x11BC834", Offset = "0x11BC834", Length = "0xC")]
		[Token(Token = "0x6001D5F")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170003B8")]
	internal SerializationInfo SerializationInfo
	{
		[Address(RVA = "0x11BF5CC", Offset = "0x11BF5CC", Length = "0x8")]
		[Token(Token = "0x6001D6F")]
		internal get { } //Length: 8
		[Address(RVA = "0x11BF5D4", Offset = "0x11BF5D4", Length = "0x8")]
		[Token(Token = "0x6001D70")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170003B9")]
	internal ISerializationSurrogate Surrogate
	{
		[Address(RVA = "0x11BF5DC", Offset = "0x11BF5DC", Length = "0x8")]
		[Token(Token = "0x6001D71")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003B3")]
	internal int TotalDependentObjects
	{
		[Address(RVA = "0x11BE490", Offset = "0x11BE490", Length = "0xC")]
		[Token(Token = "0x6001D67")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170003B6")]
	internal TypeLoadExceptionHolder TypeLoadException
	{
		[Address(RVA = "0x11BF5B4", Offset = "0x11BF5B4", Length = "0x8")]
		[Token(Token = "0x6001D6B")]
		internal get { } //Length: 8
		[Address(RVA = "0x11BF5BC", Offset = "0x11BF5BC", Length = "0x8")]
		[Token(Token = "0x6001D6C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170003B5")]
	internal bool TypeLoadExceptionReachable
	{
		[Address(RVA = "0x11BD80C", Offset = "0x11BD80C", Length = "0x10")]
		[Token(Token = "0x6001D6A")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x170003BC")]
	internal ValueTypeFixupInfo ValueFixup
	{
		[Address(RVA = "0x11BF5F4", Offset = "0x11BF5F4", Length = "0x8")]
		[Token(Token = "0x6001D76")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003AD")]
	internal bool ValueTypeFixupPerformed
	{
		[Address(RVA = "0x11BC840", Offset = "0x11BC840", Length = "0x38")]
		[Token(Token = "0x6001D60")]
		internal get { } //Length: 56
		[Address(RVA = "0x11BD81C", Offset = "0x11BD81C", Length = "0x14")]
		[Token(Token = "0x6001D61")]
		internal set { } //Length: 20
	}

	[Address(RVA = "0x11BBD1C", Offset = "0x11BBD1C", Length = "0x34")]
	[Token(Token = "0x6001D50")]
	internal ObjectHolder(long objID) { }

	[Address(RVA = "0x11BE128", Offset = "0x11BE128", Length = "0x1D4")]
	[Token(Token = "0x6001D51")]
	internal ObjectHolder(object obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, Int32[] arrayIndex) { }

	[Address(RVA = "0x11BDAA4", Offset = "0x11BDAA4", Length = "0xDC")]
	[Token(Token = "0x6001D52")]
	internal ObjectHolder(string obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, Int32[] arrayIndex) { }

	[Address(RVA = "0x11BEBB4", Offset = "0x11BEBB4", Length = "0x74")]
	[Token(Token = "0x6001D58")]
	internal void AddDependency(long dependentObject) { }

	[Address(RVA = "0x11BEAF8", Offset = "0x11BEAF8", Length = "0xBC")]
	[Token(Token = "0x6001D56")]
	internal void AddFixup(FixupHolder fixup, ObjectManager manager) { }

	[Address(RVA = "0x11BD7D4", Offset = "0x11BD7D4", Length = "0x24")]
	[Token(Token = "0x6001D54")]
	internal void DecrementFixupsRemaining(ObjectManager manager) { }

	[Address(RVA = "0x11BC0E0", Offset = "0x11BC0E0", Length = "0x20")]
	[Token(Token = "0x6001D65")]
	internal bool get_CanObjectValueChange() { }

	[Address(RVA = "0x11BC348", Offset = "0x11BC348", Length = "0x9C")]
	[Token(Token = "0x6001D64")]
	internal bool get_CanSurrogatedObjectValueChange() { }

	[Address(RVA = "0x11BC0C0", Offset = "0x11BC0C0", Length = "0x20")]
	[Token(Token = "0x6001D77")]
	internal bool get_CompletelyFixed() { }

	[Address(RVA = "0x11BF4FC", Offset = "0x11BF4FC", Length = "0x18")]
	[Token(Token = "0x6001D78")]
	internal long get_ContainerID() { }

	[Address(RVA = "0x11BF5E4", Offset = "0x11BF5E4", Length = "0x8")]
	[Token(Token = "0x6001D72")]
	internal LongList get_DependentObjects() { }

	[Address(RVA = "0x11BF59C", Offset = "0x11BF59C", Length = "0x8")]
	[Token(Token = "0x6001D66")]
	internal int get_DirectlyDependentObjects() { }

	[Address(RVA = "0x11BD6E4", Offset = "0x11BD6E4", Length = "0xC")]
	[Token(Token = "0x6001D62")]
	internal bool get_HasISerializable() { }

	[Address(RVA = "0x11BC33C", Offset = "0x11BC33C", Length = "0xC")]
	[Token(Token = "0x6001D63")]
	internal bool get_HasSurrogate() { }

	[Address(RVA = "0x11BC100", Offset = "0x11BC100", Length = "0xC")]
	[Token(Token = "0x6001D5C")]
	internal bool get_IsIncompleteObjectReference() { }

	[Address(RVA = "0x11BF5C4", Offset = "0x11BF5C4", Length = "0x8")]
	[Token(Token = "0x6001D6D")]
	internal object get_ObjectValue() { }

	[Address(RVA = "0x11BF5A4", Offset = "0x11BF5A4", Length = "0x8")]
	[Token(Token = "0x6001D68")]
	internal bool get_Reachable() { }

	[Address(RVA = "0x11BE2FC", Offset = "0x11BE2FC", Length = "0x10")]
	[Token(Token = "0x6001D5E")]
	internal bool get_RequiresDelayedFixup() { }

	[Address(RVA = "0x11BE958", Offset = "0x11BE958", Length = "0x18")]
	[Token(Token = "0x6001D74")]
	internal bool get_RequiresSerInfoFixup() { }

	[Address(RVA = "0x11BC834", Offset = "0x11BC834", Length = "0xC")]
	[Token(Token = "0x6001D5F")]
	internal bool get_RequiresValueTypeFixup() { }

	[Address(RVA = "0x11BF5CC", Offset = "0x11BF5CC", Length = "0x8")]
	[Token(Token = "0x6001D6F")]
	internal SerializationInfo get_SerializationInfo() { }

	[Address(RVA = "0x11BF5DC", Offset = "0x11BF5DC", Length = "0x8")]
	[Token(Token = "0x6001D71")]
	internal ISerializationSurrogate get_Surrogate() { }

	[Address(RVA = "0x11BE490", Offset = "0x11BE490", Length = "0xC")]
	[Token(Token = "0x6001D67")]
	internal int get_TotalDependentObjects() { }

	[Address(RVA = "0x11BF5B4", Offset = "0x11BF5B4", Length = "0x8")]
	[Token(Token = "0x6001D6B")]
	internal TypeLoadExceptionHolder get_TypeLoadException() { }

	[Address(RVA = "0x11BD80C", Offset = "0x11BD80C", Length = "0x10")]
	[Token(Token = "0x6001D6A")]
	internal bool get_TypeLoadExceptionReachable() { }

	[Address(RVA = "0x11BF5F4", Offset = "0x11BF5F4", Length = "0x8")]
	[Token(Token = "0x6001D76")]
	internal ValueTypeFixupInfo get_ValueFixup() { }

	[Address(RVA = "0x11BC840", Offset = "0x11BC840", Length = "0x38")]
	[Token(Token = "0x6001D60")]
	internal bool get_ValueTypeFixupPerformed() { }

	[Address(RVA = "0x11BF3F4", Offset = "0x11BF3F4", Length = "0x10")]
	[Token(Token = "0x6001D53")]
	private void IncrementDescendentFixups(int amount) { }

	[Address(RVA = "0x11BD870", Offset = "0x11BD870", Length = "0xC")]
	[Token(Token = "0x6001D5A")]
	internal void MarkForCompletionWhenAvailable() { }

	[Address(RVA = "0x11BD7F8", Offset = "0x11BD7F8", Length = "0x14")]
	[Token(Token = "0x6001D55")]
	internal void RemoveDependency(long id) { }

	[Address(RVA = "0x11BF5EC", Offset = "0x11BF5EC", Length = "0x8")]
	[Token(Token = "0x6001D73")]
	internal void set_DependentObjects(LongList value) { }

	[Address(RVA = "0x11BD0F0", Offset = "0x11BD0F0", Length = "0x10")]
	[Token(Token = "0x6001D5D")]
	internal void set_IsIncompleteObjectReference(bool value) { }

	[Address(RVA = "0x11BF5AC", Offset = "0x11BF5AC", Length = "0x8")]
	[Token(Token = "0x6001D69")]
	internal void set_Reachable(bool value) { }

	[Address(RVA = "0x11BC814", Offset = "0x11BC814", Length = "0x20")]
	[Token(Token = "0x6001D75")]
	internal void set_RequiresSerInfoFixup(bool value) { }

	[Address(RVA = "0x11BF5D4", Offset = "0x11BF5D4", Length = "0x8")]
	[Token(Token = "0x6001D70")]
	internal void set_SerializationInfo(SerializationInfo value) { }

	[Address(RVA = "0x11BF5BC", Offset = "0x11BF5BC", Length = "0x8")]
	[Token(Token = "0x6001D6C")]
	internal void set_TypeLoadException(TypeLoadExceptionHolder value) { }

	[Address(RVA = "0x11BD81C", Offset = "0x11BD81C", Length = "0x14")]
	[Token(Token = "0x6001D61")]
	internal void set_ValueTypeFixupPerformed(bool value) { }

	[Address(RVA = "0x11BC4E0", Offset = "0x11BC4E0", Length = "0xB8")]
	[Token(Token = "0x6001D5B")]
	internal void SetFlags() { }

	[Address(RVA = "0x11BC3E4", Offset = "0x11BC3E4", Length = "0xFC")]
	[Token(Token = "0x6001D6E")]
	internal void SetObjectValue(object obj, ObjectManager manager) { }

	[Address(RVA = "0x11BE30C", Offset = "0x11BE30C", Length = "0x184")]
	[Token(Token = "0x6001D59")]
	internal void UpdateData(object obj, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainer, FieldInfo field, Int32[] arrayIndex, ObjectManager manager) { }

	[Address(RVA = "0x11BF404", Offset = "0x11BF404", Length = "0x60")]
	[Token(Token = "0x6001D57")]
	private void UpdateDescendentDependencyChain(int amount, ObjectManager manager) { }

}

