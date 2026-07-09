using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Forms.Core.Validation;
using EPiServer.Forms.EditView.DataAnnotations;
using EPiServer.Forms.Implementation.Elements.BaseClasses;
using EPiServer.Forms.Implementation.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks.Forms
{
    [ContentType(
        DisplayName = "Ericsson consent element",
        Description = "Provides a checkbox for user to accept Ericsson privacy policy.",
        GroupName = "Custom Elements",
        GUID = "6114D5A7-965F-45FF-BF49-2486B83F2ECF")]
    [AvailableValidatorTypes(Include = new Type[] { typeof(RequiredValidator) })]
    [SiteImageUrl(StaticGraphicsFolderPath + "consent-icon.png")]
    public class ConsentElementBlock: ValidatableElementBlockBase
    {
        #region Hidden properties

        [ScaffoldColumn(false)]
        public override string Label { get => base.Label; set => base.Label = value; }

        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            Validators = "EPiServer.Forms.Implementation.Validation.RequiredValidator";
            FormElement.Validators = new List<IElementValidator>() { new RequiredValidator() };
            this.Content.Name = "Ericsson consent element";
        }
    }
}
