using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Donut Chart Block
    /// </summary>
    public class DonutChartBlockValidation : IValidate<DonutChartBlock>
    {
        public IEnumerable<ValidationError> Validate(DonutChartBlock instance)
        {
            if (instance != null)
            {
                if (instance.InputChartParameters == null || string.IsNullOrWhiteSpace(instance.InputChartParameters.ToString()))
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/required"), "Input chart parameters"),
                        PropertyName = nameof(instance.InputChartParameters),
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Error,
                    };
                }
                else
                {
                    var data = ExcelHelper.ConvertTableToGraphData(instance.InputChartParameters.ToString(), (IContent)instance);

                    if (data?.Series == null || !data.Series.Any())
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = "Chart parameters are not correct format",
                            PropertyName = nameof(instance.InputChartParameters),
                            ValidationType = ValidationErrorType.AttributeMatched,
                            Severity = ValidationErrorSeverity.Error,
                        };
                    }
                }

                if (instance.ShowValue && instance.IsActiveFirstItem)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/donutchartblock/showvalueandshowfirstvaluecannotbothselected"),
                        PropertyName = nameof(instance.ShowValue),
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Error,
                    };
                }
            }
        }
    }
}