namespace System.ComponentModel.Design;

[Token(Token = "0x2000177")]
public abstract class DesignerOptionService
{
	[DefaultMember("Item")]
	[Editor(null, "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Token(Token = "0x2000178")]
	[TypeConverter(typeof(DesignerOptionConverter))]
	internal sealed class DesignerOptionCollection : ICollection
	{
		[Token(Token = "0x2000179")]
		private sealed class WrappedPropertyDescriptor : PropertyDescriptor
		{
			[FieldOffset(Offset = "0x88")]
			[Token(Token = "0x400059A")]
			private object target; //Field offset: 0x88
			[FieldOffset(Offset = "0x90")]
			[Token(Token = "0x400059B")]
			private PropertyDescriptor property; //Field offset: 0x90

			[Token(Token = "0x170001C2")]
			public virtual AttributeCollection Attributes
			{
				[Address(RVA = "0x1742080", Offset = "0x1742080", Length = "0x1C")]
				[Token(Token = "0x6000912")]
				 get { } //Length: 28
			}

			[Token(Token = "0x170001C3")]
			public virtual Type ComponentType
			{
				[Address(RVA = "0x174209C", Offset = "0x174209C", Length = "0x20")]
				[Token(Token = "0x6000913")]
				 get { } //Length: 32
			}

			[Token(Token = "0x170001C4")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x17420BC", Offset = "0x17420BC", Length = "0x20")]
				[Token(Token = "0x6000914")]
				 get { } //Length: 32
			}

			[Token(Token = "0x170001C5")]
			public virtual Type PropertyType
			{
				[Address(RVA = "0x17420DC", Offset = "0x17420DC", Length = "0x20")]
				[Token(Token = "0x6000915")]
				 get { } //Length: 32
			}

			[Address(RVA = "0x1741FB4", Offset = "0x1741FB4", Length = "0x50")]
			[Token(Token = "0x6000911")]
			internal WrappedPropertyDescriptor(PropertyDescriptor property, object target) { }

			[Address(RVA = "0x17420FC", Offset = "0x17420FC", Length = "0x28")]
			[Token(Token = "0x6000916")]
			public virtual bool CanResetValue(object component) { }

			[Address(RVA = "0x1742080", Offset = "0x1742080", Length = "0x1C")]
			[Token(Token = "0x6000912")]
			public virtual AttributeCollection get_Attributes() { }

			[Address(RVA = "0x174209C", Offset = "0x174209C", Length = "0x20")]
			[Token(Token = "0x6000913")]
			public virtual Type get_ComponentType() { }

			[Address(RVA = "0x17420BC", Offset = "0x17420BC", Length = "0x20")]
			[Token(Token = "0x6000914")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x17420DC", Offset = "0x17420DC", Length = "0x20")]
			[Token(Token = "0x6000915")]
			public virtual Type get_PropertyType() { }

			[Address(RVA = "0x1742124", Offset = "0x1742124", Length = "0x28")]
			[Token(Token = "0x6000917")]
			public virtual object GetValue(object component) { }

			[Address(RVA = "0x174214C", Offset = "0x174214C", Length = "0x28")]
			[Token(Token = "0x6000918")]
			public virtual void ResetValue(object component) { }

			[Address(RVA = "0x1742174", Offset = "0x1742174", Length = "0x28")]
			[Token(Token = "0x6000919")]
			public virtual void SetValue(object component, object value) { }

			[Address(RVA = "0x174219C", Offset = "0x174219C", Length = "0x28")]
			[Token(Token = "0x600091A")]
			public virtual bool ShouldSerializeValue(object component) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000595")]
		private DesignerOptionService _service; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000596")]
		private string _name; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000597")]
		private object _value; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000598")]
		private ArrayList _children; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000599")]
		private PropertyDescriptorCollection _properties; //Field offset: 0x30

		[Token(Token = "0x170001BD")]
		public override int Count
		{
			[Address(RVA = "0x174182C", Offset = "0x174182C", Length = "0x2C")]
			[Token(Token = "0x6000909")]
			 get { } //Length: 44
		}

		[Token(Token = "0x170001BE")]
		public string Name
		{
			[Address(RVA = "0x17418E0", Offset = "0x17418E0", Length = "0x8")]
			[Token(Token = "0x600090A")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170001BF")]
		public PropertyDescriptorCollection Properties
		{
			[Address(RVA = "0x17418E8", Offset = "0x17418E8", Length = "0x6CC")]
			[Token(Token = "0x600090B")]
			 get { } //Length: 1740
		}

		[Token(Token = "0x170001C0")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x1742074", Offset = "0x1742074", Length = "0x8")]
			[Token(Token = "0x600090F")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001C1")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x174207C", Offset = "0x174207C", Length = "0x4")]
			[Token(Token = "0x6000910")]
			private get { } //Length: 4
		}

		[Address(RVA = "0x1742004", Offset = "0x1742004", Length = "0x44")]
		[Token(Token = "0x600090C")]
		public override void CopyTo(Array array, int index) { }

		[Address(RVA = "0x1741858", Offset = "0x1741858", Length = "0x88")]
		[Token(Token = "0x600090D")]
		private void EnsurePopulated() { }

		[Address(RVA = "0x174182C", Offset = "0x174182C", Length = "0x2C")]
		[Token(Token = "0x6000909")]
		public override int get_Count() { }

		[Address(RVA = "0x17418E0", Offset = "0x17418E0", Length = "0x8")]
		[Token(Token = "0x600090A")]
		public string get_Name() { }

		[Address(RVA = "0x17418E8", Offset = "0x17418E8", Length = "0x6CC")]
		[Token(Token = "0x600090B")]
		public PropertyDescriptorCollection get_Properties() { }

		[Address(RVA = "0x1742048", Offset = "0x1742048", Length = "0x2C")]
		[Token(Token = "0x600090E")]
		public override IEnumerator GetEnumerator() { }

		[Address(RVA = "0x1742074", Offset = "0x1742074", Length = "0x8")]
		[Token(Token = "0x600090F")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x174207C", Offset = "0x174207C", Length = "0x4")]
		[Token(Token = "0x6000910")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

	}

	[Token(Token = "0x200017A")]
	public sealed class DesignerOptionConverter : TypeConverter
	{
		[Token(Token = "0x200017B")]
		private class OptionPropertyDescriptor : PropertyDescriptor
		{
			[FieldOffset(Offset = "0x88")]
			[Token(Token = "0x400059C")]
			private DesignerOptionCollection _option; //Field offset: 0x88

			[Token(Token = "0x170001C6")]
			public virtual Type ComponentType
			{
				[Address(RVA = "0x1742828", Offset = "0x1742828", Length = "0x18")]
				[Token(Token = "0x6000920")]
				 get { } //Length: 24
			}

			[Token(Token = "0x170001C7")]
			public virtual bool IsReadOnly
			{
				[Address(RVA = "0x1742840", Offset = "0x1742840", Length = "0x8")]
				[Token(Token = "0x6000921")]
				 get { } //Length: 8
			}

			[Token(Token = "0x170001C8")]
			public virtual Type PropertyType
			{
				[Address(RVA = "0x1742848", Offset = "0x1742848", Length = "0x18")]
				[Token(Token = "0x6000922")]
				 get { } //Length: 24
			}

			[Address(RVA = "0x1742730", Offset = "0x1742730", Length = "0x38")]
			[Token(Token = "0x600091F")]
			internal OptionPropertyDescriptor(DesignerOptionCollection option) { }

			[Address(RVA = "0x1742860", Offset = "0x1742860", Length = "0x8")]
			[Token(Token = "0x6000923")]
			public virtual bool CanResetValue(object component) { }

			[Address(RVA = "0x1742828", Offset = "0x1742828", Length = "0x18")]
			[Token(Token = "0x6000920")]
			public virtual Type get_ComponentType() { }

			[Address(RVA = "0x1742840", Offset = "0x1742840", Length = "0x8")]
			[Token(Token = "0x6000921")]
			public virtual bool get_IsReadOnly() { }

			[Address(RVA = "0x1742848", Offset = "0x1742848", Length = "0x18")]
			[Token(Token = "0x6000922")]
			public virtual Type get_PropertyType() { }

			[Address(RVA = "0x1742868", Offset = "0x1742868", Length = "0x8")]
			[Token(Token = "0x6000924")]
			public virtual object GetValue(object component) { }

			[Address(RVA = "0x1742870", Offset = "0x1742870", Length = "0x4")]
			[Token(Token = "0x6000925")]
			public virtual void ResetValue(object component) { }

			[Address(RVA = "0x1742874", Offset = "0x1742874", Length = "0x4")]
			[Token(Token = "0x6000926")]
			public virtual void SetValue(object component, object value) { }

			[Address(RVA = "0x1742878", Offset = "0x1742878", Length = "0x8")]
			[Token(Token = "0x6000927")]
			public virtual bool ShouldSerializeValue(object component) { }

		}


		[Address(RVA = "0x1742820", Offset = "0x1742820", Length = "0x8")]
		[Token(Token = "0x600091E")]
		public DesignerOptionConverter() { }

		[Address(RVA = "0x1742768", Offset = "0x1742768", Length = "0xB8")]
		[Token(Token = "0x600091D")]
		public virtual object ConvertTo(ITypeDescriptorContext cxt, CultureInfo culture, object value, Type destinationType) { }

		[Address(RVA = "0x17421CC", Offset = "0x17421CC", Length = "0x564")]
		[Token(Token = "0x600091C")]
		public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext cxt, object value, Attribute[] attributes) { }

		[Address(RVA = "0x17421C4", Offset = "0x17421C4", Length = "0x8")]
		[Token(Token = "0x600091B")]
		public virtual bool GetPropertiesSupported(ITypeDescriptorContext cxt) { }

	}


	[Address(RVA = "0x1741828", Offset = "0x1741828", Length = "0x4")]
	[Token(Token = "0x6000908")]
	protected override void PopulateOptionCollection(DesignerOptionCollection options) { }

}

