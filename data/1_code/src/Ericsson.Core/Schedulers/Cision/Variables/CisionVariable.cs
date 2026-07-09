using System;
using System.Collections.Generic;
using EPiServer.DataAbstraction;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Cision.Interfaces;

namespace Ericsson.Core.Schedulers.Cision.Variables
{
    /// <inheritdoc />
    public class CisionVariable: ICisionVariable
    {
        public static readonly List<string> ImagesExtensions = new() { "jpg", "jpeg", "png", "gif", "bmp" };
        private readonly IContentTypeRepository _contentTypeRepository;
        private int _dateContainerPageTypeId;
        private int _pressReleasePageTypeId;

        static CisionVariable()
        {
        }

        public CisionVariable(IContentTypeRepository contentTypeRepository)
        {
            _contentTypeRepository = contentTypeRepository;
        }

        public int DateContainerPageTypeId
        {
            get
            {
                if (_dateContainerPageTypeId != default(int))
                {
                    return _dateContainerPageTypeId;
                }

                var contentType = _contentTypeRepository.Load<PlaceholderPage>();
                _dateContainerPageTypeId = contentType?.ID ?? default(int);
                return _dateContainerPageTypeId;
            }
        }

        public int PressReleasePageTypeId
        {
            get
            {
                if (_pressReleasePageTypeId != default(int))
                {
                    return _pressReleasePageTypeId;
                }

                var contentType = _contentTypeRepository.Load<PressReleasePage>();
                _pressReleasePageTypeId = contentType?.ID ?? default(int);
                return _pressReleasePageTypeId;
            }
        }
    }
}