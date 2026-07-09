using System;
using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Models.Blocks.Quote
{
    public class QuoteSelectionFactory
    {
        public abstract class BaseQuoteFactory : ISelectionFactory
        {
            public static SelectItem GetDefault<T>() where T : BaseQuoteFactory
            {
                var factory = Activator.CreateInstance(typeof(T)) as T;
                return factory?.SelectItemExtends?.FirstOrDefault(m => m.IsDefault) ?? new SelectItem();
            }

            protected abstract List<SelectItemExtend> SelectItemExtends { get; }

            public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
            {
                return SelectItemExtends;
            }
        }

        public class QuoteBackgroundFactory : BaseQuoteFactory
        {
            protected override List<SelectItemExtend> SelectItemExtends => new()
            {
                new() { Text = "Dark Gray", Value = "bg-almost-black" },
                new(){ Text = "Blue", Value = "bg-blue", IsDefault = true },
                new() { Text = "Dark Blue", Value = "bg-dark-blue" },
                new() { Text = "Green", Value = "bg-green" },
                new() { Text = "Orange", Value = "bg-orange" },
                new() { Text = "Purple", Value = "bg-purple" },
            };

        }

        public class QuoteMediaPositionFactory : BaseQuoteFactory
        {
            protected override List<SelectItemExtend> SelectItemExtends => new()
            {
                new() { Text = "Left", Value = "media-left" },
                new() { Text = "Right", Value = "media-right", IsDefault = true },
            };

        }

        public class SelectItemExtend : SelectItem
        {
            public bool IsDefault { get; set; }
        }
    }
}