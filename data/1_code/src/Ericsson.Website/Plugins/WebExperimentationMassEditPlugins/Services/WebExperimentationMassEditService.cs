#nullable enable
using AutoMapper;
using Ericsson.Core.Services.Interfaces.Dds;
using System;
using System.Linq;

namespace Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.Services
{
    /// <summary>
    /// Manage settings of Web experimentation mass edit plugin.
    /// </summary>
    public class WebExperimentationMassEditService
    {
        private readonly IMapper _mapper;
        private readonly IBaseDdsService<WebExperimentationMassEditPluginSettingsDdsModel> _ddsService;

        public WebExperimentationMassEditService(
            IBaseDdsService<WebExperimentationMassEditPluginSettingsDdsModel> ddsService,
            IMapper mapper)
        {
            this._ddsService = ddsService;
            this._mapper = mapper;
        }

        /// <summary>
        /// Add or edit settings for web experimentation mass edit scheduled job.
        /// </summary>
        /// <param name="input"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public bool SaveSettings(SaveSettingsInput input)
        {
            try
            {
                WebExperimentationMassEditPluginSettingsDdsModel? settingRecord = _ddsService.ListAll().FirstOrDefault() ?? new();
                _ddsService.Save(_mapper.Map(input, settingRecord));
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Get settings for plugin page.
        /// </summary>
        /// <returns></returns>
        public WebExperimentationMassEditPluginSettings? GetSettings()
        {
            WebExperimentationMassEditPluginSettingsDdsModel? settings = _ddsService.ListAll().FirstOrDefault();
            if (settings == null)
            {
                return null;
            }

            WebExperimentationMassEditPluginSettings model = _mapper.Map<WebExperimentationMassEditPluginSettings>(settings);
            return model;
        }
    }
}
