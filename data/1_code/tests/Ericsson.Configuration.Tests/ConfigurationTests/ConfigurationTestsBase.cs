using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

public class ConfigurationTestsBase<T> where T : class
{
    protected IConfiguration _configuration;
    protected readonly HashSet<string> _propertiesOnPaaSPortal;

    public ConfigurationTestsBase()
    {
        _propertiesOnPaaSPortal = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    }

    [SetUp]
    public void Setup()
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Test");

        var projectDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)
            ?.Parent?.Parent?.Parent?.Parent?.Parent?.FullName;

        if (projectDirectory == null) return;

        string websiteProjectPath = Path.Combine(projectDirectory, "src", "Ericsson.Website");
        string appsettingsPath = Path.Combine(websiteProjectPath, "appsettings.json");
        string appsettingsProductionPath = Path.Combine(websiteProjectPath, "appsettings.Production.json");

        _configuration = new ConfigurationBuilder()
            .AddJsonFile(appsettingsPath, optional: false, reloadOnChange: true)
            .AddJsonFile(appsettingsProductionPath, optional: true, reloadOnChange: true)
            .Build();

        InitializeIgnoreProperties();
    }

    [TearDown]
    public void TearDown()
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", null);
    }

    protected virtual void InitializeIgnoreProperties()
    {
        // Eridoc
        _propertiesOnPaaSPortal.Add("Username");
        _propertiesOnPaaSPortal.Add("Password");
        _propertiesOnPaaSPortal.Add("CfAccessClientId");
        _propertiesOnPaaSPortal.Add("CfAccessClientSecret");

        // Chatbot
        _propertiesOnPaaSPortal.Add("UserInfoJwtSecretKey");

        // Kaltura
        _propertiesOnPaaSPortal.Add("AdminSecret");

        //APPINSIGHTS
        _propertiesOnPaaSPortal.Add("ApplicationInsightsInstrumentationKey");

        //Jwt
        _propertiesOnPaaSPortal.Add("Audiences");
    }

    /// <summary>
    /// Default tests for all derived tests.
    /// </summary>
    [Test]
    public virtual void All_Properties_Are_Loaded_Successfully()
    {
        T config = (T)Activator.CreateInstance(typeof(T), _configuration);

        IEnumerable<PropertyInfo> properties = typeof(T).GetProperties();
        foreach (PropertyInfo property in properties)
        {
            var value = property.GetValue(config);

            if (property.PropertyType == typeof(string))
            {
                if (_propertiesOnPaaSPortal != null && _propertiesOnPaaSPortal.Contains(property.Name))
                    Assert.IsNull((string)value, ErrorFor(property.Name));
                else
                    Assert.IsNotNull((string)value, ErrorFor(property.Name));
            }
            else if (property.PropertyType == typeof(int))
            {
                if (value != null)
                    Assert.Greater((int)value, 0, ErrorFor(property.Name));
            }
            else if (property.PropertyType.IsArray
                     && _propertiesOnPaaSPortal != null
                     && !_propertiesOnPaaSPortal.Contains(property.Name))
            {
                Assert.IsNotEmpty((Array)value ?? throw new InvalidOperationException(), ErrorFor(property.Name));
            }
        }
    }

    protected string ErrorFor(string propertyName)
    {
        return $"Wrong value for '{propertyName}'.";
    }
}