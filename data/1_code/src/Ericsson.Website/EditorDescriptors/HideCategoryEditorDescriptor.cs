using EPiServer.Core;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using System;
using System.Collections.Generic;

namespace Ericsson.Website.EditorDescriptors
{
    [EditorDescriptorRegistration(TargetType = typeof(CategoryList))]
	public class HideCategoryEditorDescriptor : EditorDescriptor
	{
		public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
		{
			base.ModifyMetadata(metadata, attributes);
			if (metadata.PropertyName.Equals("icategorizable_category", StringComparison.InvariantCultureIgnoreCase))
			{
				metadata.ShowForEdit = false;
			}
		}
	}
}