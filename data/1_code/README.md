# Introduction 
This is the repository for ericsson.com website in .Net 5 and Optimizely CMS 12. Any change in the legacy repository (ericssondotcom-vnext) should be copy here as well during the migration phase.
After the migration phase, this repository should serve as the main repository and the old repository (ericssondotcom-vnext) should be decomissioned.

# Getting Started
1.	Setup development environment.
    - Install .NET 5 SDK: https://dotnet.microsoft.com/en-us/download/dotnet/5.0.
    - Update visual studio to version 16.11 or newer.
    - Setup a copy of erisson.com database (the database could be taken from the old site).
    - Checkout the `main` branch (main) of this repository.
    - Open solution in Visual Studio > Right click on `Ericsson.Website` > Select `Manage user secrets`.
    - Clone user-specific sections from `appsettings.Development.json` file (e.g: `Kestrel`, `ConnectionStrings`, `Find`) to secrets.json.
    - Modify those sections to match your local environment. **Note: The host should exactly match https://epinet5.local, otherwise the authentication with Azure AD will not work.**
    - Install the certificate file epinet5.local.pfx in App_Data folder to global trusted certificate root (password: Abc123!)
    - Add an entry to hosts file to map epinet5.local to 127.0.0.1
    - Build and start the site in Kestrel (Development env)
    - Go to https://epinet5.local/episerver/cms to trigger sign-in process. Use your ericsson account for the sign in.
2.	Software dependencies
    - Episerver CMS 12
    - Microsoft.AspNetCore.Authentication.OpenIdConnect

# Build and Test
