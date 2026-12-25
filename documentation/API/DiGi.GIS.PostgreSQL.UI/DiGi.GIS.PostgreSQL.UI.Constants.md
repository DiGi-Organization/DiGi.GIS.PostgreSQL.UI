#### [DiGi\.GIS\.PostgreSQL\.UI](DiGi.GIS.PostgreSQL.UI.Overview.md 'DiGi\.GIS\.PostgreSQL\.UI\.Overview')

## DiGi\.GIS\.PostgreSQL\.UI\.Constants Namespace
### Classes

<a name='DiGi.GIS.PostgreSQL.UI.Constants.Count'></a>

## Count Class

Provides constant counts and limits observed by the GIS PostgreSQL UI\.

```csharp
public static class Count
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Count
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.Count.BuildingDataReference_Maximum'></a>

## Count\.BuildingDataReference\_Maximum Field

Gets the largest number of references the building data table endpoint accepts in one request\.

Mirrors the cap the endpoint enforces. A county is thirty to a hundred and fifty thousand buildings, so a feature read is always paged; asking for more than this fails the whole request rather than merely being slower.

```csharp
public const int BuildingDataReference_Maximum = 10000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName'></a>

## DirectoryName Class

Provides constant directory names used within the GIS PostgreSQL UI\.

```csharp
public static class DirectoryName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → DirectoryName
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.BaseModels'></a>

## DirectoryName\.BaseModels Field

Gets the name of the folder, inside the YOLO models folder, that holds the pretrained base checkpoints such as [BaseModel](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.FileName.BaseModel 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.FileName\.BaseModel')\.

```csharp
public const string BaseModels = "base";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.Extensions'></a>

## DirectoryName\.Extensions Field

Gets the name of the folder beside this application's executable that standalone tools are deployed into\.

```csharp
public const string Extensions = "extensions";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

### Remarks
Not the same convention as `DiGi.WebAPI.WindowsService`'s `extensions` folder, which holds plugin assemblies loaded into the host process through an `AssemblyLoadContext`\. Nothing under this one is loaded into this application at all \- each subfolder is a self contained executable started as its own process, with its own dependency closure and its own configuration files\.

<a name='DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.LocalApplicationData'></a>

## DirectoryName\.LocalApplicationData Field

Gets the folder, relative to the local application data folder of the Windows user, that holds what this application remembers per user between runs, such as [UserSignInFile](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.FileName.UserSignInFile 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.FileName\.UserSignInFile')\.

```csharp
public const string LocalApplicationData = "DiGi\DiGi.GIS.PostgreSQL.UI";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

### Remarks
Not beside the executable: a deployment replaces that folder and every user of the machine shares it, while a remembered email belongs to one Windows user\.

<a name='DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.PredictionImages'></a>

## DirectoryName\.PredictionImages Field

Gets the name of the folder a county's exported orthophoto prediction images are written to\.

```csharp
public const string PredictionImages = "images";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.Reports'></a>

## DirectoryName\.Reports Field

Gets the name of the folder beside this application's executable that generated reports are written to by default \- the deployed counterpart of `user files/reports`, since the build flattens [UserFiles](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.UserFiles 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.DirectoryName\.UserFiles') into the output root\.

```csharp
public const string Reports = "reports";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.SolarContext'></a>

## DirectoryName\.SolarContext Field

Gets the name of the folder, inside [Reports](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.Reports 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.DirectoryName\.Reports'), that the solar urban\-context export writes its files to by default\.

```csharp
public const string SolarContext = "solar_context";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.UserFiles'></a>

## DirectoryName\.UserFiles Field

Gets the name of the git\-ignored folder the runner's defaults name their files through \(for example `user files/YOLO/models/model.pt`\)\.

```csharp
public const string UserFiles = "user files";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

### Remarks
The build flattens it into the output root, so once deployed a file named through it sits one segment shallower; [ConsoleAppFilePath\(string, string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppFilePath(string,string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.ConsoleAppFilePath\(string, string\)') and [ConsoleAppDeployedPath\(string, string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppDeployedPath(string,string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.ConsoleAppDeployedPath\(string, string\)') strip it the same way the runner does\.

<a name='DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.YearBuiltPredictionExtension'></a>

## DirectoryName\.YearBuiltPredictionExtension Field

Gets the name of the folder under [Extensions](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.Extensions 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.DirectoryName\.Extensions') that the headless Year Built prediction runner is deployed into\.

```csharp
public const string YearBuiltPredictionExtension = "DiGi.GIS.YOLO.UI.ConsoleApp";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

### Remarks
Assembled by `DiGi.Maintenance/Scripts/Deploy.ps1` when `IncludeYearBuiltPredictionExtension` is set, into this application's own build output, so that the deployment carries it as part of this application rather than as a folder of its own\. A machine that will never score a building is deployed without it and simply does not offer the task\.

<a name='DiGi.GIS.PostgreSQL.UI.Constants.FileName'></a>

## FileName Class

Provides constant values for configuration file names used within the GIS PostgreSQL UI\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.FileName.BaseModel'></a>

## FileName\.BaseModel Field

Gets the file name of the pretrained YOLO base checkpoint a fresh training run starts from\. Its SHA\-256 is recorded in the DiGi\.YOLO README\.

```csharp
public const string BaseModel = "yolo26x.pt";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.FileName.GISWebAPIClientConfigurationFile'></a>

## FileName\.GISWebAPIClientConfigurationFile Field

Gets the default filename of the configuration file for the Web API client\.

```csharp
public const string GISWebAPIClientConfigurationFile = "GIS_WebAPI_Client.conf";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.FileName.Model'></a>

## FileName\.Model Field

Gets the file name of the deployed YOLO detector \- the weights a Re\-train run starts from and the incumbent a training run is gated against\. No training run ever writes it\.

```csharp
public const string Model = "model.pt";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.FileName.NodeWebAPIClientConfigurationFile'></a>

## FileName\.NodeWebAPIClientConfigurationFile Field

Gets the file name of the connection file of the "DiGi Node" page: the address of the server and the operator key\.

```csharp
public const string NodeWebAPIClientConfigurationFile = "Node_WebAPI_Client.conf";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.FileName.UserSignInFile'></a>

## FileName\.UserSignInFile Field

Gets the file name of the per\-user file that remembers the email of the last successful sign\-in, in [LocalApplicationData](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.LocalApplicationData 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.DirectoryName\.LocalApplicationData') \([UserSignInFilePath\(\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.UserSignInFilePath() 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.UserSignInFilePath\(\)')\)\. It never holds a password\.

```csharp
public const string UserSignInFile = "UserSignIn.conf";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.FileName.YearBuiltPredictionConsoleApp'></a>

## FileName\.YearBuiltPredictionConsoleApp Field

Gets the file name of the headless Year Built prediction runner\.

```csharp
public const string YearBuiltPredictionConsoleApp = "DiGi.GIS.YOLO.UI.ConsoleApp.exe";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

### Remarks
The pipeline itself is not hosted in this application \- it carries the machine learning closure, which is about a gigabyte of native libraries against an application that publishes self\-contained and single\-file\. The run is handed to this executable instead, and [YearBuiltPredictionConsoleAppPath\(string, string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.YearBuiltPredictionConsoleAppPath(string,string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.YearBuiltPredictionConsoleAppPath\(string, string\)') is what finds it\.

<a name='DiGi.GIS.PostgreSQL.UI.Constants.FileName.YOLOTrainingRunOptionsResumeInfix'></a>

## FileName\.YOLOTrainingRunOptionsResumeInfix Field

Gets the infix of the file a tray resume's options are written to, beside the run folder as `<RunName>.resume-<yyyyMMdd_HHmmss>.YOLOTrainingRunOptions.json`\.

```csharp
public const string YOLOTrainingRunOptionsResumeInfix = ".resume-";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

### Remarks
The original run's `<RunName>.YOLOTrainingRunOptions.json` is the record of what that run was asked to do, so a resume never overwrites it \- the resume gets a file of its own\.

<a name='DiGi.GIS.PostgreSQL.UI.Constants.FileName.YOLOTrainingRunOptionsSuffix'></a>

## FileName\.YOLOTrainingRunOptionsSuffix Field

Gets the suffix of the file a tray training run's options are written to, beside the run folder as `<RunName>.YOLOTrainingRunOptions.json`\.

```csharp
public const string YOLOTrainingRunOptionsSuffix = ".YOLOTrainingRunOptions.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

### Remarks
Beside the run folder rather than inside it: the runner refuses a run whose folder already exists, so writing into it first would refuse every run\.

<a name='DiGi.GIS.PostgreSQL.UI.Constants.Names'></a>

## Names Class

Provides constant key names for configuration file settings within the GIS PostgreSQL UI\.

```csharp
public static class Names
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Names

<a name='DiGi.GIS.PostgreSQL.UI.Constants.Names.GISPostgreSQLConverterManagerConfigurationFile'></a>

## Names\.GISPostgreSQLConverterManagerConfigurationFile Class

Provides constant key names for [GISPostgreSQLConverterManagerConfigurationFile](DiGi.GIS.PostgreSQL.UI.Classes.md#DiGi.GIS.PostgreSQL.UI.Classes.GISPostgreSQLConverterManagerConfigurationFile 'DiGi\.GIS\.PostgreSQL\.UI\.Classes\.GISPostgreSQLConverterManagerConfigurationFile') settings\.

```csharp
public static class Names.GISPostgreSQLConverterManagerConfigurationFile
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → GISPostgreSQLConverterManagerConfigurationFile
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.Names.GISPostgreSQLConverterManagerConfigurationFile.Key'></a>

## Names\.GISPostgreSQLConverterManagerConfigurationFile\.Key Field

Gets the configuration key name for the API authorization key\.

```csharp
public const string Key = "Key";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.Names.NodeAdminClientConfigurationFile'></a>

## Names\.NodeAdminClientConfigurationFile Class

Provides constant key names for [NodeAdminClientConfigurationFile](DiGi.GIS.PostgreSQL.UI.Classes.md#DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile 'DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminClientConfigurationFile') settings\.

```csharp
public static class Names.NodeAdminClientConfigurationFile
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeAdminClientConfigurationFile
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.Names.NodeAdminClientConfigurationFile.Key'></a>

## Names\.NodeAdminClientConfigurationFile\.Key Field

Gets the configuration key name for the operator key\.

```csharp
public const string Key = "Key";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.Names.NodeAdminClientConfigurationFile.Url'></a>

## Names\.NodeAdminClientConfigurationFile\.Url Field

Gets the configuration key name for the address of the server\.

```csharp
public const string Url = "Url";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.Names.UserSignInFile'></a>

## Names\.UserSignInFile Class

Provides constant key names for the [UserSignInFile](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.FileName.UserSignInFile 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.FileName\.UserSignInFile') settings\.

```csharp
public static class Names.UserSignInFile
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserSignInFile
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.Names.UserSignInFile.Email'></a>

## Names\.UserSignInFile\.Email Field

Gets the configuration key name for the email of the last successful sign\-in\.

```csharp
public const string Email = "Email";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.NodeAdminUri'></a>

## NodeAdminUri Class

The operator routes of DiGi Node, relative to the address of the server \(DiGi\.Node `04 - Node Protocol.md`, "Operator routes"\)\.

```csharp
public static class NodeAdminUri
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeAdminUri
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.NodeAdminUri.Accounts'></a>

## NodeAdminUri\.Accounts Field

The accounts; one account is below it, under its identifier\.

```csharp
public const string Accounts = "node/admin/accounts";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.NodeAdminUri.Alarms'></a>

## NodeAdminUri\.Alarms Field

The open alarms and those of the last 90 days\.

```csharp
public const string Alarms = "node/admin/alarms";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.NodeAdminUri.Jobs'></a>

## NodeAdminUri\.Jobs Field

Jobs and workflows\.

```csharp
public const string Jobs = "node/admin/jobs";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.NodeAdminUri.Nodes'></a>

## NodeAdminUri\.Nodes Field

Every machine that was not removed\.

```csharp
public const string Nodes = "node/admin/nodes";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.NodeAdminUri.Packages'></a>

## NodeAdminUri\.Packages Field

The packages; one package is below it, under its identifier\.

```csharp
public const string Packages = "node/admin/packages";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.NodeAdminUri.Resume'></a>

## NodeAdminUri\.Resume Field

The end of stop now, everything\.

```csharp
public const string Resume = "node/admin/resume";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.NodeAdminUri.Settings'></a>

## NodeAdminUri\.Settings Field

The settings\.

```csharp
public const string Settings = "node/admin/settings";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.NodeAdminUri.Stop'></a>

## NodeAdminUri\.Stop Field

Stop now, everything\.

```csharp
public const string Stop = "node/admin/stop";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.OrtoDataAcquisitionCoverage'></a>

## OrtoDataAcquisitionCoverage Class

Provides the constants of the acquisition\-date coverage read behind the county labels of the acquisition backfill options dialog\.

```csharp
public static class OrtoDataAcquisitionCoverage
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → OrtoDataAcquisitionCoverage
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.OrtoDataAcquisitionCoverage.Timeout'></a>

## OrtoDataAcquisitionCoverage\.Timeout Field

Gets how long the coverage behind the county labels is waited for before the dialog gives up on it\.

Sent as the PostgreSQL command timeout too, so a query nobody is waiting for any more also stops on the server. One grouped statement over every county part (DiGi.GIS.PostgreSQL#134): it projects `county_id` and `reference` of `orto_datas` and never `object`, against the acquisition rows aggregated per series. Not measured against the production store yet (DiGi.GIS.WebAPI#78); on a development store of 33 695 series it answered at once. Matches the backfill's own default command timeout, and the read never holds the dialog up, so the limit only bounds how long a query lingers against a database that has stopped answering.

```csharp
public static readonly TimeSpan Timeout;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.TerrainPointDensity'></a>

## TerrainPointDensity Class

Provides the constants of the terrain point density read behind the county labels of the terrain point options dialogs\.

```csharp
public static class TerrainPointDensity
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → TerrainPointDensity
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.TerrainPointDensity.MaxConcurrentRequests'></a>

## TerrainPointDensity\.MaxConcurrentRequests Field

Gets how many density requests are in flight at once\.

Each request counts the stored points of up to `WebAPI.Constants.Terrain.MaximumDensityCountyCount` county partitions on the database server, so the 406 county parts are about nine requests. Sent one after another they are what kept the dialog closed (DiGi.GIS.PostgreSQL.UI#41); sent all at once they are nine aggregates competing with whatever else the server runs. Three is the middle.

```csharp
public const int MaxConcurrentRequests = 3;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.TerrainPointDensity.Timeout'></a>

## TerrainPointDensity\.Timeout Field

Gets how long the densities behind the county labels are waited for before the dialog gives up on them\.

Sent as the server `commandtimeout` too, so a query nobody is waiting for any more also stops on PostgreSQL. Not measured against the deployed estate yet: it replaces a read that had no limit at all (600 s per request, one request after another), and the read never holds the dialog up, so the limit only bounds how long requests linger against a server that has stopped answering.

```csharp
public static readonly TimeSpan Timeout;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.UserSession'></a>

## UserSession Class

Provides the routes and timings of a user session against the user Web API, which shares its host with the GIS Web API\.

```csharp
public static class UserSession
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserSession
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.UserSession.LoginRoute'></a>

## UserSession\.LoginRoute Field

Gets the route, relative to the host, that exchanges an email and password for a session token \(`DiGi.User.WebAPI``UserController.LoginAsync`\)\.

```csharp
public const string LoginRoute = "user/login";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.UserSession.RefreshCheckInterval'></a>

## UserSession\.RefreshCheckInterval Field

Gets how often a running task checks whether its token is due for renewal\. The check reads the token's expiry only; a request is sent once the token is within [RefreshMargin](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.UserSession.RefreshMargin 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.UserSession\.RefreshMargin'), and while a renewal keeps failing it is retried at this interval\.

```csharp
public static readonly TimeSpan RefreshCheckInterval;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.UserSession.RefreshMargin'></a>

## UserSession\.RefreshMargin Field

Gets how long before its expiry a token is replaced\. A token lives an hour \(`DiGi.User.WebAPI``Constants.Session.TokenLifetime`\) and a renewal needs a still valid token, so it is renewed early enough for [RefreshCheckInterval](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.UserSession.RefreshCheckInterval 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.UserSession\.RefreshCheckInterval') retries to outlast a short outage\.

```csharp
public static readonly TimeSpan RefreshMargin;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.UserSession.RefreshRoute'></a>

## UserSession\.RefreshRoute Field

Gets the route, relative to the host, that issues a new token for the identity of the presented one \(`UserController.Refresh`\)\.

```csharp
public const string RefreshRoute = "user/session/refresh";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.UserSession.RequestTimeout'></a>

## UserSession\.RequestTimeout Field

Gets the timeout of a sign\-in or refresh request\.

```csharp
public static readonly TimeSpan RequestTimeout;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.UserSession.SharedDataWriterRoute'></a>

## UserSession\.SharedDataWriterRoute Field

Gets the route, relative to the host, that answers whether the signed\-in account may write shared data \(`DiGi.User.WebAPI``UserController.GetSharedDataWriterAsync`\)\.

```csharp
public const string SharedDataWriterRoute = "user/shareddatawriter";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.YearBuiltPrediction'></a>

## YearBuiltPrediction Class

Provides the constants of the Year Built prediction options shown by the GIS PostgreSQL UI\.

```csharp
public static class YearBuiltPrediction
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → YearBuiltPrediction
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Constants.YearBuiltPrediction.CoverageMarkerThreshold'></a>

## YearBuiltPrediction\.CoverageMarkerThreshold Field

Gets the share of a county part's buildings that must carry a predicted year built before the part is marked as already predicted\.

Strictly exceeded, not reached: a part at exactly this share is not marked. The marker answers only "has this county been run already?", so the threshold sits well above the stray predictions a partial or interrupted run leaves and well below a finished run, which covers almost every building of the part.

```csharp
public const double CoverageMarkerThreshold = 0.1;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.PostgreSQL.UI.Constants.YearBuiltPrediction.CoverageTimeout'></a>

## YearBuiltPrediction\.CoverageTimeout Field

Gets how long the coverage behind the markers is waited for before the dialog gives up on it\.

The prediction runs are read by unpacking every year built row of the counties asked for, which took 2.6 s for 0.66 million predicted rows and grows with them - at national coverage it is expected to take about a minute. The read never holds the dialog up, so the limit only bounds how long a request lingers against a server that has stopped answering.

```csharp
public static readonly TimeSpan CoverageTimeout;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')