using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Construction;
using EPiServer.Construction.Internal;
using EPiServer.Core;
using EPiServer.Data.Entity;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Labs.LanguageManager.Business;
using EPiServer.Labs.LanguageManager.Business.Providers;
using EPiServer.Labs.LanguageManager.Models;
using EPiServer.Labs.LanguageManager.ViewModels;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Website.Extensions
{
    /// <summary>
    /// Remove metadata (description, title, keywords...) of page when duplicating content language version
    /// </summary>
    public class EricssonLanguageBranchManager : ILanguageBranchManager
    {
        private readonly ILanguageBranchManager _defaultBranchManager;
        private readonly IContentRepository _contentRepository;
        private readonly IContentVersionRepository _contentVersionRepository;
        private static IWebsiteLogger _logger;
        private readonly ILanguageBranchRepository _languageBranchRepository;
        private readonly IContentLanguageSettingsHandler _contentLanguageSettingsHandler;
        private readonly IPropertyDefinitionRepository _propertyDefinitionRepository;
        private readonly IPropertyDataFactory _propertyDataFactory;
        private readonly IPropertyBlockBuilder _propertyBlockBuilder;

        private static readonly Random RandomGenerator = new();

        private static readonly MatchEvaluator MatchEvaluatorRandomReplace =
            m => "_" + RandomGenerator.Next(100).ToString("00");

        public EricssonLanguageBranchManager(ILanguageBranchManager defaultBranchManager)
        {
            _defaultBranchManager = defaultBranchManager;
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _contentVersionRepository = ServiceLocator.Current.GetInstance<IContentVersionRepository>();
            _languageBranchRepository = ServiceLocator.Current.GetInstance<ILanguageBranchRepository>();
            _contentLanguageSettingsHandler = ServiceLocator.Current.GetInstance<IContentLanguageSettingsHandler>();
            _propertyDefinitionRepository = ServiceLocator.Current.GetInstance<IPropertyDefinitionRepository>();
            _propertyDataFactory = ServiceLocator.Current.GetInstance<IPropertyDataFactory>();
            _propertyBlockBuilder = ServiceLocator.Current.GetInstance<IPropertyBlockBuilder>();
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
        }

        public async Task<TranslationAsyncResult> CopyDataFromMasterBranch(
            ContentReference contentReference,
            string fromLanguageID,
            string toLanguageID,
            Func<object, Task<object>> transformOnCopyingValue,
            bool autoPublish = false)
        {
            fromLanguageID = fromLanguageID.Trim();
            toLanguageID = toLanguageID.Trim();
            ContentReference createdContentLink = (ContentReference)null;
            TranslationAsyncResult translationResult = new TranslationAsyncResult();
            if (!CheckAccessRightOnLanguageBranch(contentReference, toLanguageID) ||
                !_contentLanguageSettingsHandler.IsLanguageAllowedForCreation(contentReference, toLanguageID))
            {
                _logger.Debug(
                    $"User doesn't have access right to ContentRefrence {(object)contentReference} and language {(object)toLanguageID}");
                translationResult.Result = false;
                return translationResult;
            }

            IContent masterContent = this.GetPublishedOrCommonDraftVersion(contentReference, fromLanguageID);
            IContent commonDraftVersion = this.GetPublishedOrCommonDraftVersion(contentReference, toLanguageID);
            if (masterContent == null)
                throw new ContentNotFoundException(contentReference);
            if (commonDraftVersion == null)
                this.CreateLanguageBranch(contentReference, toLanguageID, out createdContentLink);
            IContent createdDestContent = _contentRepository.Get<IContent>(
                contentReference.ToReferenceWithoutVersion(), (LoaderOptions)new LanguageSelector(toLanguageID));
            createdDestContent = (createdDestContent as IReadOnly).CreateWritableClone() as IContent;
            if (transformOnCopyingValue == null)
            {
                createdDestContent.Name = masterContent.Name;
            }
            else
            {
                IContent content = createdDestContent;
                content.Name = await transformOnCopyingValue((object)masterContent.Name) as string;
                content = (IContent)null;
                if (masterContent.Property["PageURLSegment"] != null)
                    createdDestContent.Property["PageURLSegment"].Value = (object)Regex.Replace(
                        Regex.Replace(
                            Regex.Replace(
                                await transformOnCopyingValue((object)masterContent.Property["PageURLSegment"]
                                    .ToWebString().Replace('-', ' ')) as string, "\\s+", " ",
                                RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant).Trim(),
                            "\\s", "-",
                            RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant),
                        "[^a-z0-9~_\\-\\.]", MatchEvaluatorRandomReplace,
                        RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
            }

            CopyDataForNestedContentRecursive((IContentData)masterContent, (IContentData)createdDestContent,
                transformOnCopyingValue, contentReference);
            
            createdDestContent = RemoveUnnecessaryData(createdDestContent);
            
            SaveAction saveAction = SaveAction.Save | SaveAction.SkipValidation;
            SaveAction action = (createdDestContent as IVersionable).Status == VersionStatus.Published
                ? saveAction | SaveAction.ForceNewVersion
                : saveAction | SaveAction.ForceCurrentVersion;
            if (autoPublish & (object)_contentVersionRepository.LoadPublished(contentReference) != null)
                action |= SaveAction.Publish;
            try
            {
                createdContentLink =
                    _contentRepository.Save(createdDestContent, action, AccessLevel.NoAccess);
                _contentVersionRepository.SetCommonDraft(createdContentLink);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Can't duplicate content");
                translationResult.Result = false;
                return translationResult;
            }

            translationResult.Result = true;
            translationResult.ContentLink = createdContentLink;
            return translationResult;
        }

        Task<TranslationAsyncResult> ILanguageBranchManager.TranslateAndCopyDataFromMasterBranch(
            ContentReference contentReference, string fromLanguageID,
            string fromTwoLetterLanguageName, string toLanguageID, string toTwoLetterLanguageName, bool autoPublish)
        {
            return _defaultBranchManager.TranslateAndCopyDataFromMasterBranch(contentReference, fromLanguageID,
                fromTwoLetterLanguageName, toLanguageID, toTwoLetterLanguageName, autoPublish);
        }

        Task<object> ILanguageBranchManager.TranslateStringList(object inputStringList,
            IMachineTranslatorProvider translator, string fromLanguageID,
            string toLanguageID)
        {
            return _defaultBranchManager.TranslateStringList(inputStringList, translator, fromLanguageID, toLanguageID);
        }

        public bool CreateLanguageBranch(ContentReference contentLink, string languageID)
        {
            return _defaultBranchManager.CreateLanguageBranch(contentLink, languageID,
                out ContentReference outputContentLink);
        }

        public bool CreateLanguageBranch(ContentReference contentLink, string languageID,
            out ContentReference createdContentLink)
        {
            return _defaultBranchManager.CreateLanguageBranch(contentLink, languageID, out createdContentLink);
        }

        public bool DeleteLanguageBranch(ContentReference contentLink, string languageID)
        {
            return _defaultBranchManager.DeleteLanguageBranch(contentLink, languageID);
        }

        public bool GetMasterLanguageName(ContentReference contentReference, out string languageID,
            out string twoLetterLanguageName)
        {
            return _defaultBranchManager.GetMasterLanguageName(contentReference, out languageID,
                out twoLetterLanguageName);
        }

        public IEnumerable<LanguageInfo> GetSystemEnabledLanguages(ContentReference contentReference)
        {
            return _defaultBranchManager.GetSystemEnabledLanguages(contentReference);
        }

        public bool ToggleLanguageBranchActivation(ContentReference contentLink, string languageID)
        {
            return _defaultBranchManager.ToggleLanguageBranchActivation(contentLink, languageID);
        }

        public IContent GetPublishedOrCommonDraftVersion(ContentReference contentReference, string languageID)
        {
            return _defaultBranchManager.GetPublishedOrCommonDraftVersion(contentReference, languageID);
        }

        #region Private methods

        /// <summary>
        /// Copies the data for nested content recursively.
        /// </summary>
        /// <param name="sourceContentData">The source content data.</param>
        /// <param name="targetContentData">The target content data.</param>
        /// <param name="transformOnCopyingValue">perform a transformation on copying property's value</param>
        /// <param name="contentReference"></param>
        private async Task CopyDataForNestedContentRecursive(
            IContentData sourceContentData,
            IContentData targetContentData,
            Func<object, Task<object>> transformOnCopyingValue,
            ContentReference contentReference)
        {
            foreach (PropertyData destProp in targetContentData.Property.Where<PropertyData>(
                         (Func<PropertyData, bool>)(pd =>
                             pd.IsLanguageSpecific && !pd.IsMetaData && !pd.IsReadOnly &&
                             !ExcludedProperties.Contains<string>(contentReference.ProviderName + "." + pd.Name))))
            {
                object obj1 = sourceContentData.Property[destProp.Name].Value;
                if (IsNotTranslatable(destProp))
                    destProp.Value = obj1;
                else if (destProp.Value is IContentData)
                {
                    IContentData targetContentData1 = destProp.Value as IContentData;
                    await CopyDataForNestedContentRecursive(
                        sourceContentData.Property[destProp.Name] as IContentData, targetContentData1,
                        transformOnCopyingValue, contentReference);
                }
                else if (destProp is PropertyCollection)
                {
                    PropertyDefinition propertyDefinition =
                        _propertyDefinitionRepository.Load(destProp.PropertyDefinitionID);
                    PropertyData itemProperty =
                        _propertyDataFactory.CreateItemProperty(propertyDefinition);
                    Type type = Nullable.GetUnderlyingType(itemProperty.PropertyValueType);
                    if ((object)type == null)
                        type = itemProperty.PropertyValueType;
                    IList list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(type));
                    if (obj1 != null)
                    {
                        if (itemProperty is IPropertyBlock blockItemProperty)
                        {
                            foreach (IContentData sourceContentData1 in (IEnumerable<IContentData>)
                                     (obj1 as IReadOnlyCollection<IContentData>))
                            {
                                IPropertyBlock blockProperty = blockItemProperty;
                                if (blockProperty != null)
                                    _propertyBlockBuilder.AddProperties(blockProperty,
                                        propertyDefinition.Type as BlockPropertyDefinitionType);
                                await CopyDataForNestedContentRecursive(sourceContentData1,
                                    (IContentData)blockProperty, transformOnCopyingValue, contentReference);
                                list.Add((object)blockProperty.Block);
                                blockProperty = (IPropertyBlock)null;
                            }
                        }
                        else
                        {
                            foreach (object obj2 in obj1 as IEnumerable)
                            {
                                object obj3 = obj2 is IReadOnly ? ((IReadOnly)obj2).CreateWritableClone() : obj2;
                                if (transformOnCopyingValue != null && obj3 != null)
                                    obj3 = await transformOnCopyingValue(obj3);
                                list.Add(obj3);
                            }
                        }

                        blockItemProperty = (IPropertyBlock)null;
                    }

                    destProp.Value = (object)list;
                    propertyDefinition = (PropertyDefinition)null;
                    list = (IList)null;
                }
                else
                {
                    destProp.Value = obj1 is IReadOnly ? ((IReadOnly)obj1).CreateWritableClone() : obj1;
                    if (transformOnCopyingValue != null && destProp.Value != null)
                        this.TryToAssignStringToProperty(await transformOnCopyingValue((object)destProp), destProp);
                }
            }
        }

        /// <summary>
        /// assign <paramref name="obj"/> to <paramref name="prop"/> might lead to exception because <paramref name="prop"/> cannot accept string >255.
        /// We try to shorten it before assigning again.
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="prop"></param>
        /// <returns></returns>
        private void TryToAssignStringToProperty(object obj, PropertyData prop)
        {
            try
            {
                prop.Value = obj;
            }
            catch (EPiServerException ex)
            {
                if (ex.Message.Contains("exceeded")) // exceeded 255 characters
                {
                    prop.Value = ((string)obj).Substring(0, 255);
                }
                else
                {
                    throw;
                }
            }
        }

        private bool CheckAccessRightOnLanguageBranch(ContentReference contentReference, string languageID)
        {
            IEnumerable<ILocalizable> source = _contentRepository.GetLanguageBranches<IContentData>(contentReference)
                .Cast<ILocalizable>();
            IContent content1 = source.FirstOrDefault() as IContent;
            IContent content2 =
                source.FirstOrDefault((Func<ILocalizable, bool>)(l => l.Language.Name == languageID)) as IContent;
            LanguageBranch languageBranch = _languageBranchRepository.Load(languageID);
            if (content2 == null)
            {
                if ((!content1.QueryDistinctAccess(AccessLevel.Create)
                        ? 0
                        : (languageBranch.QueryEditAccessRights(PrincipalInfo.CurrentPrincipal) ? 1 : 0)) == 0)
                    return false;
            }
            else if ((!content1.QueryDistinctAccess(AccessLevel.Edit)
                         ? 0
                         : (languageBranch.QueryEditAccessRights(PrincipalInfo.CurrentPrincipal) ? 1 : 0)) == 0)
                return false;

            return true;
        }

        private static bool IsNotTranslatable(PropertyData destProp)
        {
            switch (destProp)
            {
                case PropertyDropDownList _:
                case PropertyUrl _:
                case PropertyDate _:
                case PropertyGuid _:
                case PropertyAppSettings _:
                case PropertyAppSettingsMultiple _:
                case PropertyCheckBoxList _:
                case PropertyLanguage _:
                case PropertyTimeSpan _:
                case PropertyBlob _:
                    return true;
                default:
                    return destProp is PropertySelector;
            }
        }

        /// <summary>
        /// Remove data in some properties
        /// </summary>
        /// <param name="content">The destination content data</param>
        /// <returns></returns>
        private IContent RemoveUnnecessaryData(IContent content)
        {
            IContent returnedData = null;

            if (content is PublicContentPage publicContentPage)
            {
                //metadata
                publicContentPage.MetaTitle = null;
                publicContentPage.MetaKeywords = null;
                publicContentPage.MetaDescription = null;
                publicContentPage.ShareDescription = null;
                publicContentPage.ShareImageAlt = null;

                returnedData = publicContentPage;
            }

            return returnedData ?? content;
        }
        
        private IEnumerable<string> ExcludedProperties => (IEnumerable<string>) new string[1]
        {
            "CatalogContent.SeoUri"
        };

        #endregion
    }
}