#nullable enable
using EPiServer.DataAccess.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Microsoft.Extensions.Logging;

namespace Ericsson.Core.Injection.Core.PropertyConverters
{
    public class CustomLazyPropertyValueLoader : LazyPropertyValueLoader
    {
        private readonly IContextModeResolver _contextModeResolver;

        public CustomLazyPropertyValueLoader(
            ServiceAccessor<ContentLoadDB> dataAccess,
            IContextModeResolver contextAccessor,
            ILogger<LazyPropertyValueLoader> logger) : base(dataAccess, logger)
        {
            _contextModeResolver = contextAccessor;
        }

        public override void SetValue(PropertyData property, PropertyDataRecord dataRecord, PropertyValueConverterContext context)
        {
            base.SetValue(property, dataRecord, context);
        }

        public override void SetValue(PropertyData property, PropertyDataRecord dataRecord, PropertyValueConverterContext context,
            Func<string, Type, object> valueConverter)
        {
            base.SetValue(property, dataRecord, context, valueConverter);
            if (_contextModeResolver.CurrentMode == ContextMode.Edit)
            {
                return;
            }

            if (LazyLoadPropertyEditMode.EditMode.Value)
            {
                return;
            }

            if (property.Value is IList<ContentReference> contentReferences)
            {
                property.Value = contentReferences.Where(_ => !ContentReference.IsNullOrEmpty(_)).ToList();
            }
        }
    }

    public class LazyLoadPropertyEditMode : IDisposable
    {
        public static readonly AsyncLocal<bool> EditMode = new();
        private static AsyncLocal<bool>? _editModePreviousValue;

        public LazyLoadPropertyEditMode()
        {
            _editModePreviousValue = EditMode;
            EditMode.Value = true;
        }

        public void Dispose()
        {
            EditMode.Value = _editModePreviousValue?.Value ?? false;
        }
    }
}