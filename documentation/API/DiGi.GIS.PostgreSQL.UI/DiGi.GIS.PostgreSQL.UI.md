#### [DiGi\.GIS\.PostgreSQL\.UI](DiGi.GIS.PostgreSQL.UI.Overview.md 'DiGi\.GIS\.PostgreSQL\.UI\.Overview')

## DiGi\.GIS\.PostgreSQL\.UI Namespace
### Classes

<a name='DiGi.GIS.PostgreSQL.UI.Convert'></a>

## Convert Class

```csharp
public static class Convert
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Convert
### Methods

<a name='DiGi.GIS.PostgreSQL.UI.Convert.ToSystem_String(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.YOLO.UI.Classes.YOLOExclusionBoundingBox_)'></a>

## Convert\.ToSystem\_String\(this IEnumerable\<YOLOExclusionBoundingBox\>\) Method

Formats exclusion boxes as the training dialog's box editor shows them: one box per line, `minX; minY; maxX; maxY` in EPSG:2180 \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\.UI\#39\)\.

Numbers are written in invariant culture with the round-trip format, so [TryParseYOLOExclusionBoundingBoxes\(string, List&lt;YOLOExclusionBoundingBox&gt;, string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.TryParseYOLOExclusionBoundingBoxes(string,System.Collections.Generic.List_DiGi.GIS.YOLO.UI.Classes.YOLOExclusionBoundingBox_,string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.TryParseYOLOExclusionBoundingBoxes\(string, System\.Collections\.Generic\.List\<DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOExclusionBoundingBox\>, string\)') reads back exactly the boxes that were written, on any machine culture.

```csharp
public static string ToSystem_String(this System.Collections.Generic.IEnumerable<DiGi.GIS.YOLO.UI.Classes.YOLOExclusionBoundingBox>? yOLOExclusionBoundingBoxes);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Convert.ToSystem_String(thisSystem.Collections.Generic.IEnumerable_DiGi.GIS.YOLO.UI.Classes.YOLOExclusionBoundingBox_).yOLOExclusionBoundingBoxes'></a>

`yOLOExclusionBoundingBoxes` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOExclusionBoundingBox](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.classes.yoloexclusionboundingbox 'DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOExclusionBoundingBox')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The boxes, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, empty for no boxes; null boxes are skipped\.

<a name='DiGi.GIS.PostgreSQL.UI.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.GIS.PostgreSQL.UI.Create.GISPostgreSQLConverterManagerConfigurationFile(string)'></a>

## Create\.GISPostgreSQLConverterManagerConfigurationFile\(string\) Method

Creates a new instance of a [GISPostgreSQLConverterManagerConfigurationFile\(string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Create.GISPostgreSQLConverterManagerConfigurationFile(string) 'DiGi\.GIS\.PostgreSQL\.UI\.Create\.GISPostgreSQLConverterManagerConfigurationFile\(string\)') from the specified path or default location\.

```csharp
public static DiGi.GIS.PostgreSQL.UI.Classes.GISPostgreSQLConverterManagerConfigurationFile? GISPostgreSQLConverterManagerConfigurationFile(string? path=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Create.GISPostgreSQLConverterManagerConfigurationFile(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The optional path to the configuration file\. If omitted, resolves from the executing assembly's location\.

#### Returns
[GISPostgreSQLConverterManagerConfigurationFile](DiGi.GIS.PostgreSQL.UI.Classes.md#DiGi.GIS.PostgreSQL.UI.Classes.GISPostgreSQLConverterManagerConfigurationFile 'DiGi\.GIS\.PostgreSQL\.UI\.Classes\.GISPostgreSQLConverterManagerConfigurationFile')  
A [GISPostgreSQLConverterManagerConfigurationFile\(string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Create.GISPostgreSQLConverterManagerConfigurationFile(string) 'DiGi\.GIS\.PostgreSQL\.UI\.Create\.GISPostgreSQLConverterManagerConfigurationFile\(string\)') instance if successful; otherwise, null\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.HttpClient_NodeAdmin(DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile,System.Net.Http.HttpMessageHandler)'></a>

## Create\.HttpClient\_NodeAdmin\(NodeAdminClientConfigurationFile, HttpMessageHandler\) Method

Creates the client of the operator routes: the address of the connection file and its key in the header `key`\.

The key leaves the machine only over HTTPS; plain HTTP is accepted for this machine itself. Redirects are not followed, so the key never reaches another address.

```csharp
public static System.Net.Http.HttpClient? HttpClient_NodeAdmin(DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile? nodeAdminClientConfigurationFile, System.Net.Http.HttpMessageHandler? httpMessageHandler=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Create.HttpClient_NodeAdmin(DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile,System.Net.Http.HttpMessageHandler).nodeAdminClientConfigurationFile'></a>

`nodeAdminClientConfigurationFile` [NodeAdminClientConfigurationFile](DiGi.GIS.PostgreSQL.UI.Classes.md#DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile 'DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminClientConfigurationFile')

The connection file\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.HttpClient_NodeAdmin(DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile,System.Net.Http.HttpMessageHandler).httpMessageHandler'></a>

`httpMessageHandler` [System\.Net\.Http\.HttpMessageHandler](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpmessagehandler 'System\.Net\.Http\.HttpMessageHandler')

The handler that sends the requests, or null for a handler of its own\. The client does not dispose a handler that was passed\.

#### Returns
[System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')  
The client, or null without a file, a key or an address the key may be sent to\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.NodeAdminClientConfigurationFile(string)'></a>

## Create\.NodeAdminClientConfigurationFile\(string\) Method

Reads the connection file of the "DiGi Node" page\.

```csharp
public static DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile? NodeAdminClientConfigurationFile(string? path=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Create.NodeAdminClientConfigurationFile(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the file, or null for `Node_WebAPI_Client.conf` beside the application\.

#### Returns
[NodeAdminClientConfigurationFile](DiGi.GIS.PostgreSQL.UI.Classes.md#DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile 'DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminClientConfigurationFile')  
The file, or null when there is none or it cannot be read\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.NodeAdminResponseAsync(System.Net.Http.HttpClient,System.Net.Http.HttpRequestMessage,System.Threading.CancellationToken)'></a>

## Create\.NodeAdminResponseAsync\(HttpClient, HttpRequestMessage, CancellationToken\) Method

Sends one request to an operator route and reads the answer\. A request is sent once: an action is never repeated on its own\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminResponse> NodeAdminResponseAsync(System.Net.Http.HttpClient? httpClient, System.Net.Http.HttpRequestMessage httpRequestMessage, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Create.NodeAdminResponseAsync(System.Net.Http.HttpClient,System.Net.Http.HttpRequestMessage,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client of [HttpClient\_NodeAdmin\(NodeAdminClientConfigurationFile, HttpMessageHandler\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Create.HttpClient_NodeAdmin(DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile,System.Net.Http.HttpMessageHandler) 'DiGi\.GIS\.PostgreSQL\.UI\.Create\.HttpClient\_NodeAdmin\(DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminClientConfigurationFile, System\.Net\.Http\.HttpMessageHandler\)')\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.NodeAdminResponseAsync(System.Net.Http.HttpClient,System.Net.Http.HttpRequestMessage,System.Threading.CancellationToken).httpRequestMessage'></a>

`httpRequestMessage` [System\.Net\.Http\.HttpRequestMessage](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httprequestmessage 'System\.Net\.Http\.HttpRequestMessage')

The request\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.NodeAdminResponseAsync(System.Net.Http.HttpClient,System.Net.Http.HttpRequestMessage,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAdminResponse](DiGi.GIS.PostgreSQL.UI.Classes.md#DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminResponse 'DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminResponse')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer; a server that cannot be reached is an unsuccessful answer with its reason\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.NodeAdminSettingRows(DiGi.Node.Classes.NodeSettingsResult)'></a>

## Create\.NodeAdminSettingRows\(NodeSettingsResult\) Method

The lines of the Settings list: one per setting the server lists, in its order\.

Everything about a setting is what the server says: the page keeps no list of its own, so a setting added on the server is complete here without a new build. An answer that names no levels offers the value for everybody only, and the server still refuses what may not be set.

```csharp
public static System.Collections.Generic.List<DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminSettingRow>? NodeAdminSettingRows(DiGi.Node.Classes.NodeSettingsResult? nodeSettingsResult);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Create.NodeAdminSettingRows(DiGi.Node.Classes.NodeSettingsResult).nodeSettingsResult'></a>

`nodeSettingsResult` [DiGi\.Node\.Classes\.NodeSettingsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingsresult 'DiGi\.Node\.Classes\.NodeSettingsResult')

The answer of the server\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeAdminSettingRow](DiGi.GIS.PostgreSQL.UI.Classes.md#DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminSettingRow 'DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminSettingRow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The lines, or null for no answer\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.VisualBackgroundTasks(DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverterManager,DiGi.GIS.WebAPI.Classes.GISWebAPIManager,DiGi.GIS.PostgreSQL.UI.Enums.Mode,string)'></a>

## Create\.VisualBackgroundTasks\(GISPostgreSQLConverterManager, UserPostgreSQLConverterManager, GISWebAPIManager, Mode, string\) Method

Creates and returns a sorted list of visual background tasks based on the specified operation mode and available managers\.

```csharp
public static System.Collections.Generic.List<DiGi.UI.WPF.Interfaces.IVisualBackgroundTask>? VisualBackgroundTasks(DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager? gISPostgreSQLConverterManager, DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverterManager? userPostgreSQLConverterManager, DiGi.GIS.WebAPI.Classes.GISWebAPIManager? gISWebAPIManager, DiGi.GIS.PostgreSQL.UI.Enums.Mode mode, string? yearBuiltPredictionConsoleAppPath=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Create.VisualBackgroundTasks(DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverterManager,DiGi.GIS.WebAPI.Classes.GISWebAPIManager,DiGi.GIS.PostgreSQL.UI.Enums.Mode,string).gISPostgreSQLConverterManager'></a>

`gISPostgreSQLConverterManager` [DiGi\.GIS\.PostgreSQL\.Classes\.GISPostgreSQLConverterManager](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.gispostgresqlconvertermanager 'DiGi\.GIS\.PostgreSQL\.Classes\.GISPostgreSQLConverterManager')

The manager responsible for PostgreSQL conversion operations\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.VisualBackgroundTasks(DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverterManager,DiGi.GIS.WebAPI.Classes.GISWebAPIManager,DiGi.GIS.PostgreSQL.UI.Enums.Mode,string).userPostgreSQLConverterManager'></a>

`userPostgreSQLConverterManager` [DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverterManager](https://learn.microsoft.com/en-us/dotnet/api/digi.user.postgresql.classes.userpostgresqlconvertermanager 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverterManager')

The manager holding the converter for the user database, or null where no User\_PostgreSQL\_Main\.conf names one\. Users live in their own database rather than in the one the rest of this application works against\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.VisualBackgroundTasks(DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverterManager,DiGi.GIS.WebAPI.Classes.GISWebAPIManager,DiGi.GIS.PostgreSQL.UI.Enums.Mode,string).gISWebAPIManager'></a>

`gISWebAPIManager` [DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.webapi.classes.giswebapimanager 'DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager')

The manager responsible for interacting with the PostgreSQL Web API\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.VisualBackgroundTasks(DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverterManager,DiGi.GIS.WebAPI.Classes.GISWebAPIManager,DiGi.GIS.PostgreSQL.UI.Enums.Mode,string).mode'></a>

`mode` [Mode](DiGi.GIS.PostgreSQL.UI.Enums.md#DiGi.GIS.PostgreSQL.UI.Enums.Mode 'DiGi\.GIS\.PostgreSQL\.UI\.Enums\.Mode')

The operation mode \(Server, Client, or both\) that determines which tasks are instantiated\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.VisualBackgroundTasks(DiGi.GIS.PostgreSQL.Classes.GISPostgreSQLConverterManager,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverterManager,DiGi.GIS.WebAPI.Classes.GISWebAPIManager,DiGi.GIS.PostgreSQL.UI.Enums.Mode,string).yearBuiltPredictionConsoleAppPath'></a>

`yearBuiltPredictionConsoleAppPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An explicit path to the headless Year Built prediction runner, or null to let [YearBuiltPredictionConsoleAppPath\(string, string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.YearBuiltPredictionConsoleAppPath(string,string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.YearBuiltPredictionConsoleAppPath\(string, string\)') probe for it\. A test supplies one to decide whether that task is offered without deploying the runner, the same seam its resolver already carries\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.UI\.WPF\.Interfaces\.IVisualBackgroundTask](https://learn.microsoft.com/en-us/dotnet/api/digi.ui.wpf.interfaces.ivisualbackgroundtask 'DiGi\.UI\.WPF\.Interfaces\.IVisualBackgroundTask')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
A list of [DiGi\.UI\.WPF\.Interfaces\.IVisualBackgroundTask](https://learn.microsoft.com/en-us/dotnet/api/digi.ui.wpf.interfaces.ivisualbackgroundtask 'DiGi\.UI\.WPF\.Interfaces\.IVisualBackgroundTask') objects sorted by name, or null if not applicable\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptions(DiGi.GIS.PostgreSQL.UI.Enums.YOLOTrainingScenario,string,DiGi.GIS.YOLO.UI.Classes.YOLOTrainingRunOptions)'></a>

## Create\.YOLOTrainingRunOptions\(YOLOTrainingScenario, string, YOLOTrainingRunOptions\) Method

Creates the options of a tray YOLO detector training run with the defaults of the given scenario applied\.

Starts from a copy of [yOLOTrainingRunOptions](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptions(DiGi.GIS.PostgreSQL.UI.Enums.YOLOTrainingScenario,string,DiGi.GIS.YOLO.UI.Classes.YOLOTrainingRunOptions).yOLOTrainingRunOptions 'DiGi\.GIS\.PostgreSQL\.UI\.Create\.YOLOTrainingRunOptions\(DiGi\.GIS\.PostgreSQL\.UI\.Enums\.YOLOTrainingScenario, string, DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingRunOptions\)\.yOLOTrainingRunOptions') - the run the operator had before - or from the class defaults, and overwrites only what the scenario decides, so the counties, the folders, the device and the interpreter survive a switch between scenarios:

[Retrain](DiGi.GIS.PostgreSQL.UI.Enums.md#DiGi.GIS.PostgreSQL.UI.Enums.YOLOTrainingScenario.Retrain 'DiGi\.GIS\.PostgreSQL\.UI\.Enums\.YOLOTrainingScenario\.Retrain'): the start weights are the deployed model.pt, the epoch ceiling is 150, and the dataset folder is resumed ([DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingDatasetOptions\.Resume](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.classes.yolotrainingdatasetoptions.resume 'DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingDatasetOptions\.Resume') on), so the chosen counties are appended to it.

[Fresh](DiGi.GIS.PostgreSQL.UI.Enums.md#DiGi.GIS.PostgreSQL.UI.Enums.YOLOTrainingScenario.Fresh 'DiGi\.GIS\.PostgreSQL\.UI\.Enums\.YOLOTrainingScenario\.Fresh'): the start weights are the pretrained yolo26x.pt, the epoch ceiling is 300, and the dataset folder is not resumed, so the runner refuses a folder that already holds a dataset and the dataset is built fresh.

Both weights files are named relative to the runner and resolved against it here ([ConsoleAppFilePath\(string, string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppFilePath(string,string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.ConsoleAppFilePath\(string, string\)')), because the runner resolves a relative start path against its own directory and this application would otherwise check a different file. A file that is not found keeps the absolute path the runner's deployed layout gives it ([ConsoleAppDeployedPath\(string, string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppDeployedPath(string,string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.ConsoleAppDeployedPath\(string, string\)')), so the preflight names the place it looked rather than a relative name.

The dialog offers no control for most dataset members, and their class defaults are this surface's answer: the confidence, the split, the label check sizes, the legacy cut-off and the request sizes are the values the runner's README describes. Two defaults are set here rather than taken: [DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingDatasetOptions\.CountOnly](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.classes.yolotrainingdatasetoptions.countonly 'DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingDatasetOptions\.CountOnly') is forced off, because the committed runner template ships it on and a counting run trains nothing; and an empty [DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingRunOptions\.Steps](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.classes.yolotrainingrunoptions.steps 'DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingRunOptions\.Steps') is replaced by all five steps written out, because the runner reads an empty list as "all steps" and the dialog would otherwise show no step ticked for a run that runs every one. [DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingDatasetOptions\.WeightsPaths](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.classes.yolotrainingdatasetoptions.weightspaths 'DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingDatasetOptions\.WeightsPaths') defaults to the incumbent model.pt; the runner adds the candidate itself.

```csharp
public static DiGi.GIS.YOLO.UI.Classes.YOLOTrainingRunOptions YOLOTrainingRunOptions(DiGi.GIS.PostgreSQL.UI.Enums.YOLOTrainingScenario yOLOTrainingScenario, string? consoleAppPath, DiGi.GIS.YOLO.UI.Classes.YOLOTrainingRunOptions? yOLOTrainingRunOptions=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptions(DiGi.GIS.PostgreSQL.UI.Enums.YOLOTrainingScenario,string,DiGi.GIS.YOLO.UI.Classes.YOLOTrainingRunOptions).yOLOTrainingScenario'></a>

`yOLOTrainingScenario` [YOLOTrainingScenario](DiGi.GIS.PostgreSQL.UI.Enums.md#DiGi.GIS.PostgreSQL.UI.Enums.YOLOTrainingScenario 'DiGi\.GIS\.PostgreSQL\.UI\.Enums\.YOLOTrainingScenario')

The scenario whose defaults are applied\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptions(DiGi.GIS.PostgreSQL.UI.Enums.YOLOTrainingScenario,string,DiGi.GIS.YOLO.UI.Classes.YOLOTrainingRunOptions).consoleAppPath'></a>

`consoleAppPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full path of the runner's executable the weights are resolved against, or null to leave relative names as they are\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptions(DiGi.GIS.PostgreSQL.UI.Enums.YOLOTrainingScenario,string,DiGi.GIS.YOLO.UI.Classes.YOLOTrainingRunOptions).yOLOTrainingRunOptions'></a>

`yOLOTrainingRunOptions` [DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingRunOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.classes.yolotrainingrunoptions 'DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingRunOptions')

The options to start from, which are copied rather than changed; or null to start from the class defaults\.

#### Returns
[DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingRunOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.classes.yolotrainingrunoptions 'DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingRunOptions')  
A new options instance carrying the scenario's defaults\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptionsFile(string,string,bool,string,System.DateTimeOffset,bool)'></a>

## Create\.YOLOTrainingRunOptionsFile\(string, string, bool, string, DateTimeOffset, bool\) Method

Writes a tray training run's options into a new file beside the run folder and never overwrites an existing one \- the file is the record of what a run was asked to do \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\.UI\#20\)\.

<b>A resume</b> writes `<RunName>.resume-<yyyyMMdd_HHmmss>.YOLOTrainingRunOptions.json`, so the original run's `<RunName>.YOLOTrainingRunOptions.json` is left untouched. Should two resumes start within the same second, `_2`, `_3` ... is appended to the later one.

<b>A run with the Training step</b> writes `<RunName>.YOLOTrainingRunOptions.json`. The preflight has already refused a taken run name, so that file cannot exist; if it does anyway, the run is refused here, naming the path, rather than written under another name.

<b>A run without the Training step</b> always writes `yyyyMMdd_HHmmss.YOLOTrainingRunOptions.json`, whatever the run name box says, because its run name describes nothing it creates. Should two such runs start within the same second, `_2`, `_3` ... is appended to the later one.

The file is opened with [System\.IO\.FileMode\.CreateNew](https://learn.microsoft.com/en-us/dotnet/api/system.io.filemode.createnew 'System\.IO\.FileMode\.CreateNew'), so a file that appears between the check and the write is not overwritten either.

```csharp
public static string? YOLOTrainingRunOptionsFile(string directory, string? runName, bool train, string contents, System.DateTimeOffset dateTimeOffset, bool resume=false);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptionsFile(string,string,bool,string,System.DateTimeOffset,bool).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The existing directory the file is written into\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptionsFile(string,string,bool,string,System.DateTimeOffset,bool).runName'></a>

`runName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The run name; used when [train](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptionsFile(string,string,bool,string,System.DateTimeOffset,bool).train 'DiGi\.GIS\.PostgreSQL\.UI\.Create\.YOLOTrainingRunOptionsFile\(string, string, bool, string, System\.DateTimeOffset, bool\)\.train') or [resume](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptionsFile(string,string,bool,string,System.DateTimeOffset,bool).resume 'DiGi\.GIS\.PostgreSQL\.UI\.Create\.YOLOTrainingRunOptionsFile\(string, string, bool, string, System\.DateTimeOffset, bool\)\.resume') is true\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptionsFile(string,string,bool,string,System.DateTimeOffset,bool).train'></a>

`train` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the run includes the Training step\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptionsFile(string,string,bool,string,System.DateTimeOffset,bool).contents'></a>

`contents` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The serialized options\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptionsFile(string,string,bool,string,System.DateTimeOffset,bool).dateTimeOffset'></a>

`dateTimeOffset` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time a run without training, or a resume, is named after\.

<a name='DiGi.GIS.PostgreSQL.UI.Create.YOLOTrainingRunOptionsFile(string,string,bool,string,System.DateTimeOffset,bool).resume'></a>

`resume` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the run continues an interrupted one; a resume's own file is named after it and the original is never touched\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The path of the written file, or null when a training run's file already exists or no free name was found\.

<a name='DiGi.GIS.PostgreSQL.UI.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.GIS.PostgreSQL.UI.Modify.NodeAdminPostAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Core.Interfaces.ISerializableObject,System.Threading.CancellationToken)'></a>

## Modify\.NodeAdminPostAsync\(this HttpClient, string, ISerializableObject, CancellationToken\) Method

Sends an action to an operator route\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminResponse> NodeAdminPostAsync(this System.Net.Http.HttpClient? httpClient, string requestUri, DiGi.Core.Interfaces.ISerializableObject serializableObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Modify.NodeAdminPostAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Core.Interfaces.ISerializableObject,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client of [HttpClient\_NodeAdmin\(NodeAdminClientConfigurationFile, HttpMessageHandler\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Create.HttpClient_NodeAdmin(DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile,System.Net.Http.HttpMessageHandler) 'DiGi\.GIS\.PostgreSQL\.UI\.Create\.HttpClient\_NodeAdmin\(DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminClientConfigurationFile, System\.Net\.Http\.HttpMessageHandler\)')\.

<a name='DiGi.GIS.PostgreSQL.UI.Modify.NodeAdminPostAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Core.Interfaces.ISerializableObject,System.Threading.CancellationToken).requestUri'></a>

`requestUri` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The route, relative to the address of the server\.

<a name='DiGi.GIS.PostgreSQL.UI.Modify.NodeAdminPostAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Core.Interfaces.ISerializableObject,System.Threading.CancellationToken).serializableObject'></a>

`serializableObject` [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')

The body, with the reason of the operator\.

<a name='DiGi.GIS.PostgreSQL.UI.Modify.NodeAdminPostAsync(thisSystem.Net.Http.HttpClient,string,DiGi.Core.Interfaces.ISerializableObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAdminResponse](DiGi.GIS.PostgreSQL.UI.Classes.md#DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminResponse 'DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminResponse')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.GIS.PostgreSQL.UI.Modify.WriteLastUserEmail(string,string)'></a>

## Modify\.WriteLastUserEmail\(string, string\) Method

Remembers the email of a successful sign\-in for this Windows user, so that the next [UserSignInWindow](DiGi.GIS.PostgreSQL.UI.Windows.md#DiGi.GIS.PostgreSQL.UI.Windows.UserSignInWindow 'DiGi\.GIS\.PostgreSQL\.UI\.Windows\.UserSignInWindow') opens with it filled in \([LastUserEmail\(string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.LastUserEmail(string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.LastUserEmail\(string\)')\)\. Only the email is written \- never a password or a token\.

Called after the sign-in succeeded rather than when the dialog was closed, so a mistyped email never replaces one that works. Remembering is a convenience: a file that cannot be written is logged as a warning and the run goes on.

```csharp
public static bool WriteLastUserEmail(string? email, string? path=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Modify.WriteLastUserEmail(string,string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email to remember\.

<a name='DiGi.GIS.PostgreSQL.UI.Modify.WriteLastUserEmail(string,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file to write, or null for [UserSignInFilePath\(\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.UserSignInFilePath() 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.UserSignInFilePath\(\)')\. Its folder is created when missing\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the email was written; false when it is blank, there is no file to write to or the write failed\.

<a name='DiGi.GIS.PostgreSQL.UI.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Fields

<a name='DiGi.GIS.PostgreSQL.UI.Query.Count_AutoResumeMax'></a>

## Query\.Count\_AutoResumeMax Field

Gets the largest number of automatic resumes a tray run may ask for\.

```csharp
private const int Count_AutoResumeMax = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.GIS.PostgreSQL.UI.Query.BDLClientId(string)'></a>

## Query\.BDLClientId\(string\) Method

Returns the BDL API client identifier of this machine: the `ClientId` key of `BDL.conf` beside the application, where the build copies the git\-ignored `user files` folder \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#149\)\.

A registered client id raises the BDL limits well above the anonymous ones, which stopped a full write after 8 units. The value is a secret: it is read, never written or logged.

```csharp
public static string? BDLClientId(string? path=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.BDLClientId(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The configuration file, or null for `BDL.conf` in [System\.AppContext\.BaseDirectory](https://learn.microsoft.com/en-us/dotnet/api/system.appcontext.basedirectory 'System\.AppContext\.BaseDirectory')\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The client identifier, or null when the file or the key is missing or empty\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppDeployedPath(string,string)'></a>

## Query\.ConsoleAppDeployedPath\(string, string\) Method

Returns the absolute path a headless runner will use for a path named relative to it, whether or not anything exists there yet \- a folder it writes into, such as `user files/reports`, or a file whose absence a preflight has to name\.

A rooted path is returned through [FullPath\(string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.FullPath(string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.FullPath\(string\)'). A relative one is placed under the runner's folder with a leading [UserFiles](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.UserFiles 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.DirectoryName\.UserFiles') segment removed, which is the layout the build deploys: the git-ignored folder is flattened into the output root, both in a workspace `bin` and on a deployed machine.

Resolved here rather than left to the runner, so that the path written into an options file is the one this application checked and named back - not one the other process resolves against a different directory.

```csharp
public static string? ConsoleAppDeployedPath(string? consoleAppPath, string? path);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppDeployedPath(string,string).consoleAppPath'></a>

`consoleAppPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full path of the runner's executable\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppDeployedPath(string,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path, absolute or relative to the runner\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The absolute path; the path as [FullPath\(string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.FullPath(string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.FullPath\(string\)') returns it when there is no runner folder to place it under; or null when it is null or blank\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppExitCodeAsync(string,System.Collections.Generic.IEnumerable_string_,string,System.IProgress_long_,System.Action_string_,System.Threading.CancellationToken)'></a>

## Query\.ConsoleAppExitCodeAsync\(string, IEnumerable\<string\>, string, IProgress\<long\>, Action\<string\>, CancellationToken\) Method

Runs the headless `DiGi.GIS.YOLO.UI.ConsoleApp` with the given arguments, logs everything it prints, reports its progress lines and returns the exit code it ended with\.

Both output streams are read as they arrive - a child whose output nobody drains blocks on a full pipe, and these runs talk for hours. Every standard output line is logged, and a `[PROGRESS]` line is read through the runner's own [DiGi\.GIS\.YOLO\.UI\.Query\.ProgressCount\(System\.String\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.query.progresscount#digi-gis-yolo-ui-query-progresscount(system-string) 'DiGi\.GIS\.YOLO\.UI\.Query\.ProgressCount\(System\.String\)') rather than a format literal, so a format that ever drifts costs the progress reporting and nothing else. Standard error lines are logged as warnings.

The exit code is named rather than numbered, read off the runner's own [DiGi\.GIS\.YOLO\.UI\.Enums\.YearBuiltPredictionExitCode](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.enums.yearbuiltpredictionexitcode 'DiGi\.GIS\.YOLO\.UI\.Enums\.YearBuiltPredictionExitCode'); a code this application does not recognise is logged as the number it is and still returned.

<b>Cancelling kills the whole process tree</b> rather than winding the run down: the interpreter is a grandchild, and killing only the runner would leave it holding a graphics card with nothing waiting for it. Whatever the run was writing may be half written. A cancelled wait returns [DiGi\.GIS\.YOLO\.UI\.Enums\.YearBuiltPredictionExitCode\.Cancelled](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.enums.yearbuiltpredictionexitcode.cancelled 'DiGi\.GIS\.YOLO\.UI\.Enums\.YearBuiltPredictionExitCode\.Cancelled').

```csharp
public static System.Threading.Tasks.Task<System.Nullable<DiGi.GIS.YOLO.UI.Enums.YearBuiltPredictionExitCode>> ConsoleAppExitCodeAsync(string consoleAppPath, System.Collections.Generic.IEnumerable<string>? arguments, string name, System.IProgress<long>? progress=null, System.Action<string>? information=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppExitCodeAsync(string,System.Collections.Generic.IEnumerable_string_,string,System.IProgress_long_,System.Action_string_,System.Threading.CancellationToken).consoleAppPath'></a>

`consoleAppPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full path of the runner's executable\. Its folder is the working directory the runner starts in\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppExitCodeAsync(string,System.Collections.Generic.IEnumerable_string_,string,System.IProgress_long_,System.Action_string_,System.Threading.CancellationToken).arguments'></a>

`arguments` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The arguments, each passed through [System\.Diagnostics\.ProcessStartInfo\.ArgumentList](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.processstartinfo.argumentlist 'System\.Diagnostics\.ProcessStartInfo\.ArgumentList') rather than a quoted string, so a path ending in a separator cannot escape its own closing quote\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppExitCodeAsync(string,System.Collections.Generic.IEnumerable_string_,string,System.IProgress_long_,System.Action_string_,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the run the log lines are headed with, for example "Year built prediction"\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppExitCodeAsync(string,System.Collections.Generic.IEnumerable_string_,string,System.IProgress_long_,System.Action_string_,System.Threading.CancellationToken).progress'></a>

`progress` [System\.IProgress&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')

The receiver of the processed item counts the runner reports, or null\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppExitCodeAsync(string,System.Collections.Generic.IEnumerable_string_,string,System.IProgress_long_,System.Action_string_,System.Threading.CancellationToken).information'></a>

`information` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

The receiver of every standard output line, in order, or null\. It is called on the output pump, not on the caller's thread\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppExitCodeAsync(string,System.Collections.Generic.IEnumerable_string_,string,System.IProgress_long_,System.Action_string_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that stops the run by killing its process tree\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.GIS\.YOLO\.UI\.Enums\.YearBuiltPredictionExitCode](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.enums.yearbuiltpredictionexitcode 'DiGi\.GIS\.YOLO\.UI\.Enums\.YearBuiltPredictionExitCode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The exit code the runner ended with; [DiGi\.GIS\.YOLO\.UI\.Enums\.YearBuiltPredictionExitCode\.Cancelled](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.enums.yearbuiltpredictionexitcode.cancelled 'DiGi\.GIS\.YOLO\.UI\.Enums\.YearBuiltPredictionExitCode\.Cancelled') when the token stopped it; or null when it could not be started, or failed while it was being watched\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppFilePath(string,string)'></a>

## Query\.ConsoleAppFilePath\(string, string\) Method

Finds an existing file named relative to a headless runner rather than to this application \- the weights and data files the runner's defaults name, such as `user files/YOLO/models/model.pt`\.

Three candidates in order: the path as given when it is absolute, then the path under the runner's folder, then the path under the runner's folder with a leading [UserFiles](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.UserFiles 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.DirectoryName\.UserFiles') segment removed. The build flattens that git-ignored folder into the output root, so a file named through it sits one segment shallower once deployed; the runner's own resolver strips the segment the same way, and this mirrors it rather than guessing.

A relative path is never tried against this application's own current directory: the runner starts in its own folder, so that is the only directory a relative name means anything in, and a file found beside this application would be a different file with the same name.

Only an existing file is returned. A caller that needs a path to write into, or a path to name in a refusal, uses [ConsoleAppDeployedPath\(string, string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppDeployedPath(string,string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.ConsoleAppDeployedPath\(string, string\)').

```csharp
public static string? ConsoleAppFilePath(string? consoleAppPath, string? path);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppFilePath(string,string).consoleAppPath'></a>

`consoleAppPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full path of the runner's executable\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.ConsoleAppFilePath(string,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file path, absolute or relative to the runner\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The absolute path of the file found, or null when the path is blank or no candidate exists\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.CountyCode(string)'></a>

## Query\.CountyCode\(string\) Method

Returns the four\-digit county code a PRG address point belongs to\.

The code is the first four digits of the seven-digit TERYT commune code (`TERYTGminy`): voivodeship, county, commune and commune type. It is a code, not a key - a county of disconnected territory holds one row per polygon part, so the identifiers are resolved from it with the `idsbycode` endpoint rather than assumed.

```csharp
public static string? CountyCode(string? TERYTGminy);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.CountyCode(string).TERYTGminy'></a>

`TERYTGminy` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The seven\-digit TERYT commune code of an address point\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The four\-digit county code; null when the input is null, shorter than four characters or its first four characters are not digits\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.FileSHA256Async(string,System.Threading.CancellationToken)'></a>

## Query\.FileSHA256Async\(string, CancellationToken\) Method

Computes the SHA\-256 of a file, streamed block by block rather than read into memory \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\.UI\#38\)\.

A release of an open building dataset reaches hundreds of gigabytes, so the digest is computed while the file is read, and the read observes the cancellation token - a cancelled run stops between blocks instead of only after the whole file.

The digest is the lowercase hexadecimal form. A path that does not name an existing file answers null rather than throwing, and a read failure is logged and answers null, so a caller cannot silently store an empty or malformed digest as provenance.

```csharp
public static System.Threading.Tasks.Task<string?> FileSHA256Async(string? path, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.FileSHA256Async(string,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file to hash\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.FileSHA256Async(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result is the lowercase hexadecimal SHA\-256 of the file, or null when the file does not exist or could not be read\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.FullPath(string)'></a>

## Query\.FullPath\(string\) Method

Returns the absolute form of a path this application hands to another process\.

The two processes do not share a working directory - this one runs from wherever the tray application was started, a runner from beside its own executable - so a relative path names a different folder on each side, and neither would report anything wrong. Made absolute here, before it is written into an options file, it means the same thing to both.

A path this machine cannot even form is returned exactly as it was typed, so that the run fails naming what the operator wrote rather than something this method invented from it.

```csharp
public static string? FullPath(string? path);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.FullPath(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path to resolve against this process's current directory\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The absolute path; the path unchanged when it cannot be formed; or null when it is null or blank\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.InterruptedYOLOTrainingRun(string,string,string,string,System.Threading.CancellationToken)'></a>

## Query\.InterruptedYOLOTrainingRun\(string, string, string, string, CancellationToken\) Method

Returns what an interrupted training run named by [projectDirectory](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.InterruptedYOLOTrainingRun(string,string,string,string,System.Threading.CancellationToken).projectDirectory 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.InterruptedYOLOTrainingRun\(string, string, string, string, System\.Threading\.CancellationToken\)\.projectDirectory') and [runName](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.InterruptedYOLOTrainingRun(string,string,string,string,System.Threading.CancellationToken).runName 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.InterruptedYOLOTrainingRun\(string, string, string, string, System\.Threading\.CancellationToken\)\.runName') holds when it can be resumed, or `null` when there is nothing to offer\.

A run is interruptible when its folder exists, holds `weights\last.pt`, has no completed `<RunName>.pt`, and the checkpoint can be read and is unfinished. [DiGi\.YOLO\.Query\.YOLOCheckpointInformation\(System\.String,System\.String,System\.String,System\.Threading\.CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.yolo.query.yolocheckpointinformation#digi-yolo-query-yolocheckpointinformation(system-string-system-string-system-string-system-threading-cancellationtoken) 'DiGi\.YOLO\.Query\.YOLOCheckpointInformation\(System\.String,System\.String,System\.String,System\.Threading\.CancellationToken\)') reads the epoch, the ceiling and the recorded arguments; the caller decides what to do with them.

This is the detection [YOLOTrainingOptionsWindow](DiGi.GIS.PostgreSQL.UI.Windows.md#DiGi.GIS.PostgreSQL.UI.Windows.YOLOTrainingOptionsWindow 'DiGi\.GIS\.PostgreSQL\.UI\.Windows\.YOLOTrainingOptionsWindow') offers and the task's preflight repeats, so both agree on which folders are interruptible. It runs the interpreter, so a machine that cannot read a checkpoint simply offers nothing.

```csharp
public static DiGi.YOLO.Classes.YOLOCheckpointInformation? InterruptedYOLOTrainingRun(string? projectDirectory, string? runName, string? pythonPath, string? workingDirectory, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.InterruptedYOLOTrainingRun(string,string,string,string,System.Threading.CancellationToken).projectDirectory'></a>

`projectDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The absolute directory the run folder is created in\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.InterruptedYOLOTrainingRun(string,string,string,string,System.Threading.CancellationToken).runName'></a>

`runName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The run name: the name of its folder under [projectDirectory](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.InterruptedYOLOTrainingRun(string,string,string,string,System.Threading.CancellationToken).projectDirectory 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.InterruptedYOLOTrainingRun\(string, string, string, string, System\.Threading\.CancellationToken\)\.projectDirectory')\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.InterruptedYOLOTrainingRun(string,string,string,string,System.Threading.CancellationToken).pythonPath'></a>

`pythonPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the CPython interpreter, a command name on PATH, or `null` to search PATH\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.InterruptedYOLOTrainingRun(string,string,string,string,System.Threading.CancellationToken).workingDirectory'></a>

`workingDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory the checkpoint script is written to and run in, or `null` to use [projectDirectory](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.InterruptedYOLOTrainingRun(string,string,string,string,System.Threading.CancellationToken).projectDirectory 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.InterruptedYOLOTrainingRun\(string, string, string, string, System\.Threading\.CancellationToken\)\.projectDirectory')\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.InterruptedYOLOTrainingRun(string,string,string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe\.

#### Returns
[DiGi\.YOLO\.Classes\.YOLOCheckpointInformation](https://learn.microsoft.com/en-us/dotnet/api/digi.yolo.classes.yolocheckpointinformation 'DiGi\.YOLO\.Classes\.YOLOCheckpointInformation')  
The checkpoint information of the interrupted run, or `null` when it is not one\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.IsYOLOTrainingStallOptionsValid(int,System.Nullable_System.TimeSpan_,string)'></a>

## Query\.IsYOLOTrainingStallOptionsValid\(int, Nullable\<TimeSpan\>, string\) Method

Returns whether the automatic\-resume count and the stall limit are usable, and the reason when they are not, so the dialog and the task's preflight refuse with the same words\.

The count has to be 0 to [Count\_AutoResumeMax](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.Count_AutoResumeMax 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.Count\_AutoResumeMax'): 0 keeps the runner's behaviour of no retries, and above the ceiling a run would retry a fault indefinitely rather than report it. The limit, when given, has to be at least one minute; empty means the runner's default of 15 minutes and is not validated here. A limit of zero would disable the stall detection, which is the opposite of what the box asks for, so it is refused.

```csharp
public static bool IsYOLOTrainingStallOptionsValid(int autoResumeCount, System.Nullable<System.TimeSpan> inactivityTimeout, out string? reason);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.IsYOLOTrainingStallOptionsValid(int,System.Nullable_System.TimeSpan_,string).autoResumeCount'></a>

`autoResumeCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of automatic resumes allowed in one run\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.IsYOLOTrainingStallOptionsValid(int,System.Nullable_System.TimeSpan_,string).inactivityTimeout'></a>

`inactivityTimeout` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The span without output after which the training is treated as stalled, or null for the runner's default\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.IsYOLOTrainingStallOptionsValid(int,System.Nullable_System.TimeSpan_,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reason the pair cannot be used, or null when it can\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the pair can be used; otherwise false\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.JsonResponseAsync(thisSystem.Net.Http.HttpClient,string,int,System.Threading.CancellationToken)'></a>

## Query\.JsonResponseAsync\(this HttpClient, string, int, CancellationToken\) Method

Sends a GET whose 404 or 204 means "nothing stored there" rather than a failure, which `DiGi.WebAPI.Query.GetAsync` cannot tell apart: it throws for every unsuccessful answer, the valid 404 included \(DiGi\.GIS\.PostgreSQL\.UI\#51\)\.

Any other unsuccessful answer is logged at Error with the request and its status, and a transport failure or the timeout elapsing is logged with its exception; both answer a failure, never an empty result. A transport failure, a timeout or a transient status (502, 503, 504, 408, 429) is first retried up to 3 times, waiting 2 s, 4 s and 8 s, because the GET is idempotent and one dropped connection must not fail a multi-hour run. Only a cancellation through [cancellationToken](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.JsonResponseAsync(thisSystem.Net.Http.HttpClient,string,int,System.Threading.CancellationToken).cancellationToken 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.JsonResponseAsync\(this System\.Net\.Http\.HttpClient, string, int, System\.Threading\.CancellationToken\)\.cancellationToken') is rethrown.

```csharp
public static System.Threading.Tasks.Task<(bool Succeeded,string? Json)> JsonResponseAsync(this System.Net.Http.HttpClient? httpClient, string? requestUri, int commandTimeout, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.JsonResponseAsync(thisSystem.Net.Http.HttpClient,string,int,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client the request is sent with\. A null client answers a failure\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.JsonResponseAsync(thisSystem.Net.Http.HttpClient,string,int,System.Threading.CancellationToken).requestUri'></a>

`requestUri` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The request URI, relative to the client's base address\. A blank URI answers a failure\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.JsonResponseAsync(thisSystem.Net.Http.HttpClient,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds of the request; 0 or less leaves it unbounded here\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.JsonResponseAsync(thisSystem.Net.Http.HttpClient,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used to cancel the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result is \(true, body\) for a 2xx answer with a body, \(true, null\) for 404, 204 or an empty body, and \(false, null\) for any other answer or a transport failure\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.LastUserEmail(string)'></a>

## Query\.LastUserEmail\(string\) Method

Returns the email of the last successful sign\-in of this Windows user, which [UserSignInWindow](DiGi.GIS.PostgreSQL.UI.Windows.md#DiGi.GIS.PostgreSQL.UI.Windows.UserSignInWindow 'DiGi\.GIS\.PostgreSQL\.UI\.Windows\.UserSignInWindow') is opened with so that only the password has to be typed\.

Remembering is a convenience: a file that is missing, unreadable or holds no email gives null, and the window then asks for the email as before.

```csharp
public static string? LastUserEmail(string? path=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.LastUserEmail(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file to read, or null for [UserSignInFilePath\(\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.UserSignInFilePath() 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.UserSignInFilePath\(\)')\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The remembered email, trimmed, or null when there is none\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminGetAsync(thisSystem.Net.Http.HttpClient,string,System.Threading.CancellationToken)'></a>

## Query\.NodeAdminGetAsync\(this HttpClient, string, CancellationToken\) Method

Reads an operator route\.

```csharp
public static System.Threading.Tasks.Task<DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminResponse> NodeAdminGetAsync(this System.Net.Http.HttpClient? httpClient, string requestUri, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminGetAsync(thisSystem.Net.Http.HttpClient,string,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client of [HttpClient\_NodeAdmin\(NodeAdminClientConfigurationFile, HttpMessageHandler\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Create.HttpClient_NodeAdmin(DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile,System.Net.Http.HttpMessageHandler) 'DiGi\.GIS\.PostgreSQL\.UI\.Create\.HttpClient\_NodeAdmin\(DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminClientConfigurationFile, System\.Net\.Http\.HttpMessageHandler\)')\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminGetAsync(thisSystem.Net.Http.HttpClient,string,System.Threading.CancellationToken).requestUri'></a>

`requestUri` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The route, relative to the address of the server\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminGetAsync(thisSystem.Net.Http.HttpClient,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAdminResponse](DiGi.GIS.PostgreSQL.UI.Classes.md#DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminResponse 'DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminResponse')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminMessage(System.Net.HttpStatusCode,string)'></a>

## Query\.NodeAdminMessage\(HttpStatusCode, string\) Method

Says for the operator why an operator route refused a request\.

```csharp
public static string NodeAdminMessage(System.Net.HttpStatusCode httpStatusCode, string? json);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminMessage(System.Net.HttpStatusCode,string).httpStatusCode'></a>

`httpStatusCode` [System\.Net\.HttpStatusCode](https://learn.microsoft.com/en-us/dotnet/api/system.net.httpstatuscode 'System\.Net\.HttpStatusCode')

The status of the answer\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminMessage(System.Net.HttpStatusCode,string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The body of the answer\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The message; the message of the server is kept, because it names for example the range of a setting\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminRequestUri(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int)'></a>

## Query\.NodeAdminRequestUri\(Nullable\<NodeJobStatus\>, Nullable\<Guid\>, int\) Method

The route that lists jobs and workflows\.

```csharp
public static string NodeAdminRequestUri(System.Nullable<DiGi.Node.Enums.NodeJobStatus> nodeJobStatus, System.Nullable<System.Guid> nodeId, int take);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminRequestUri(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int).nodeJobStatus'></a>

`nodeJobStatus` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only this state, or null for every state\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminRequestUri(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only this machine, or null for every machine\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminRequestUri(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int).take'></a>

`take` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest number of jobs, and of workflows\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The route with its query\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminRequestUri(System.Nullable_int_)'></a>

## Query\.NodeAdminRequestUri\(Nullable\<int\>\) Method

The route that reads the settings\.

```csharp
public static string NodeAdminRequestUri(System.Nullable<int> userId);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminRequestUri(System.Nullable_int_).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account whose values are read too, or null for the values for everybody only\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The route with its query\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminResult_T_(string)'></a>

## Query\.NodeAdminResult\<T\>\(string\) Method

Reads the result an operator route answered with\.

```csharp
public static T? NodeAdminResult<T>(string? json)
    where T : class, DiGi.Core.Interfaces.ISerializableObject;
```
#### Type parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminResult_T_(string).T'></a>

`T`

The type of the result\.
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminResult_T_(string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The body of the answer\.

#### Returns
[T](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.NodeAdminResult_T_(string).T 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.NodeAdminResult\<T\>\(string\)\.T')  
The result, or null when the body is none, such as the page of a proxy under a success status\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminText(object)'></a>

## Query\.NodeAdminText\(object\) Method

Writes a value of the "DiGi Node" page as its text: a time in the local zone, an enum by its description, an account by its address and number\.

```csharp
public static string NodeAdminText(object? value);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminText(object).value'></a>

`value` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The value\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text; empty for no value\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminText_Json(string)'></a>

## Query\.NodeAdminText\_Json\(string\) Method

Writes a JSON text of the server, such as the evidence of a dispute, over several lines\.

```csharp
public static string NodeAdminText_Json(string? json);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminText_Json(string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JSON text\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The indented text; the text as it is when it is no JSON; empty for no text\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminUserId(string)'></a>

## Query\.NodeAdminUserId\(string\) Method

The number of the account typed or chosen on the "DiGi Node" page: a number, or a text of the list, which ends in `(#number)` or is `#number`\.

```csharp
public static System.Nullable<int> NodeAdminUserId(string? text);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminUserId(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The number, or null when the text names none\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminUsers(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminNode_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminJob_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminWorkflow_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminPackage_)'></a>

## Query\.NodeAdminUsers\(IEnumerable\<NodeAdminNode\>, IEnumerable\<NodeAdminJob\>, IEnumerable\<NodeAdminWorkflow\>, IEnumerable\<NodeAdminPackage\>\) Method

The accounts the lists of the page name: owners of machines and packages, and accounts of jobs and workflows\.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.NodeUser> NodeAdminUsers(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeAdminNode>? nodeAdminNodes, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeAdminJob>? nodeAdminJobs, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeAdminWorkflow>? nodeAdminWorkflows, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeAdminPackage>? nodeAdminPackages);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminUsers(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminNode_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminJob_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminWorkflow_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminPackage_).nodeAdminNodes'></a>

`nodeAdminNodes` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeAdminNode](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminnode 'DiGi\.Node\.Classes\.NodeAdminNode')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The machines\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminUsers(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminNode_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminJob_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminWorkflow_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminPackage_).nodeAdminJobs'></a>

`nodeAdminJobs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeAdminJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminjob 'DiGi\.Node\.Classes\.NodeAdminJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The jobs\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminUsers(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminNode_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminJob_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminWorkflow_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminPackage_).nodeAdminWorkflows'></a>

`nodeAdminWorkflows` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeAdminWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminworkflow 'DiGi\.Node\.Classes\.NodeAdminWorkflow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The workflows\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.NodeAdminUsers(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminNode_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminJob_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminWorkflow_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeAdminPackage_).nodeAdminPackages'></a>

`nodeAdminPackages` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeAdminPackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminpackage 'DiGi\.Node\.Classes\.NodeAdminPackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The packages\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
Each account once, by address and then number\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingFileFilter(string)'></a>

## Query\.OpenBuildingFileFilter\(string\) Method

Builds the filter string of the add\-files dialog for an open building dataset: its own file type first, then All Files, so a release published in a format nobody foresaw can still be picked \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\.UI\#55\)\.

The extensions come from [OpenBuildingFileType\(string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingFileType(string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.OpenBuildingFileType\(string\)'); several of them share one entry (`*.gz;*.geojsonl`), which is how the open file dialog takes a list of patterns. A dataset with no known type gets All Files alone, not a duplicate of it.

```csharp
public static string OpenBuildingFileFilter(string? datasetKey);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingFileFilter(string).datasetKey'></a>

`datasetKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The dataset key the tray row fixed, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The filter in the `name|pattern|name|pattern` form the open file dialog expects\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingFileType(string)'></a>

## Query\.OpenBuildingFileType\(string\) Method

Maps an open building dataset key to the file type its release comes in: the name the add\-files dialog shows and the extensions it accepts \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\.UI\#55\)\.

The Microsoft release is a tree of `part-<n>-<guid>.c000.csv.gz` files holding gzipped line-delimited GeoJSON, so it accepts `gz` as well as `geojsonl` - the reader recognises gzip by its first bytes, not by the extension. GHS-OBAT lists its GeoPackage only: the release also ships a CSV of the same rows, and importing both would duplicate every row, so the CSV stays reachable through All Files but is never offered or collected by default.

An unknown or empty key answers the wildcard, which makes the dialog and the folder read accept every file.

```csharp
public static (string FileTypeName,string[] Extensions) OpenBuildingFileType(string? datasetKey);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingFileType(string).datasetKey'></a>

`datasetKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The dataset key the tray row fixed, or null\. Case and surrounding white space are ignored\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
The type name and the extensions without the leading dot, lower case; the single extension `*` when the key names no known dataset\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingImportOptionsMessage(DiGi.GIS.PostgreSQL.Classes.PostgreSQLOpenBuildingImportTaskOptions)'></a>

## Query\.OpenBuildingImportOptionsMessage\(PostgreSQLOpenBuildingImportTaskOptions\) Method

Names why a set of open building import options cannot start a run, or answers null when it can \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\.UI\#38\)\.

The same rules the core task enforces are asked here first, so the operator is told what is missing while the options dialog is still open, instead of a run that starts and then fails into a log line. The core task stays the final gate - this is the earlier, friendlier copy of it.

The checks are ordered from what the release is to what it covers: the dataset key, the two columns the register keys on, the source files, the quadkey of every Microsoft file (its own `quadkey=` folder, or the typed quadkey for a file without one), and exactly one scope form - a county list or a bounding box, never both and never neither.

```csharp
public static string? OpenBuildingImportOptionsMessage(DiGi.GIS.PostgreSQL.Classes.PostgreSQLOpenBuildingImportTaskOptions? postgreSQLOpenBuildingImportTaskOptions);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingImportOptionsMessage(DiGi.GIS.PostgreSQL.Classes.PostgreSQLOpenBuildingImportTaskOptions).postgreSQLOpenBuildingImportTaskOptions'></a>

`postgreSQLOpenBuildingImportTaskOptions` [DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOpenBuildingImportTaskOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.postgresqlopenbuildingimporttaskoptions 'DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOpenBuildingImportTaskOptions')

The options to check, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The message naming the first problem found, or null when the options can start a run\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingMatchOptionsMessage(DiGi.GIS.PostgreSQL.Classes.PostgreSQLOpenBuildingMatchTaskOptions)'></a>

## Query\.OpenBuildingMatchOptionsMessage\(PostgreSQLOpenBuildingMatchTaskOptions\) Method

Names why a set of open building match options cannot start a run, or answers null when it can \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\.UI\#57\)\.

The rules the core task ([DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOpenBuildingMatchTask](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.postgresqlopenbuildingmatchtask 'DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOpenBuildingMatchTask'), DiGi-Organization/DiGi.GIS.PostgreSQL#127) enforces are asked here first, so the operator is told what is wrong while the options dialog is still open instead of from a refused run's log; the core task stays the final gate. The rule parameters are checked here only: the core task takes them as given, so a share above one or a negative area would run and quietly match nothing.

The checks, in order: the datasets (null is all five footprint datasets; an empty set, an unknown key or GHS-OBAT - centroids, never matched - is refused), the five rule parameters (finite; the IoU threshold and the minimum overlap share between 0 and 1, the minimum area, the centroid distance and the boundary margin not negative), and exactly one scope form - a county list or a bounding box with an area.

```csharp
public static string? OpenBuildingMatchOptionsMessage(DiGi.GIS.PostgreSQL.Classes.PostgreSQLOpenBuildingMatchTaskOptions? postgreSQLOpenBuildingMatchTaskOptions);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingMatchOptionsMessage(DiGi.GIS.PostgreSQL.Classes.PostgreSQLOpenBuildingMatchTaskOptions).postgreSQLOpenBuildingMatchTaskOptions'></a>

`postgreSQLOpenBuildingMatchTaskOptions` [DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOpenBuildingMatchTaskOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.postgresqlopenbuildingmatchtaskoptions 'DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOpenBuildingMatchTaskOptions')

The options to check, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The message naming the first problem found, or null when the options can start a run\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingPlanningMeasureOptionsMessage(DiGi.GIS.PostgreSQL.Classes.PostgreSQLOpenBuildingPlanningMeasureTaskOptions)'></a>

## Query\.OpenBuildingPlanningMeasureOptionsMessage\(PostgreSQLOpenBuildingPlanningMeasureTaskOptions\) Method

Names why a set of open building planning measure options cannot start a run, or answers null when it can \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\#128\)\.

Asked while the options dialog is still open, and again by the tray task, so a run that would be refused or would compute nothing is named before it starts. The checks, in order: the datasets (null is BDOT10k and all five footprint datasets; an empty set, GHS-OBAT - centroids - or an unknown key is refused), the minimum areas (at least one, each 0 or more), the grid cell sizes (each above 0; none computes no grid), the search distance (above 0) and exactly one scope form - a county list or a bounding box with an area.

```csharp
public static string? OpenBuildingPlanningMeasureOptionsMessage(DiGi.GIS.PostgreSQL.Classes.PostgreSQLOpenBuildingPlanningMeasureTaskOptions? postgreSQLOpenBuildingPlanningMeasureTaskOptions);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingPlanningMeasureOptionsMessage(DiGi.GIS.PostgreSQL.Classes.PostgreSQLOpenBuildingPlanningMeasureTaskOptions).postgreSQLOpenBuildingPlanningMeasureTaskOptions'></a>

`postgreSQLOpenBuildingPlanningMeasureTaskOptions` [DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOpenBuildingPlanningMeasureTaskOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.postgresqlopenbuildingplanningmeasuretaskoptions 'DiGi\.GIS\.PostgreSQL\.Classes\.PostgreSQLOpenBuildingPlanningMeasureTaskOptions')

The options to check, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The message naming the first problem found, or null when the options can start a run\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingSourcePaths(string,string)'></a>

## Query\.OpenBuildingSourcePaths\(string, string\) Method

Collects the source files of an open building dataset below a folder, so a release that comes as a tree \- Microsoft ships one file in each of its `quadkey=<digits>` folders \- is added in one step \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\.UI\#55\)\.

Only the files of the dataset's type are returned ([OpenBuildingFileType\(string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingFileType(string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.OpenBuildingFileType\(string\)')): the Microsoft catalog `dataset-links.csv` beside the release folders is not one, and neither is a manifest or a report. The extension is compared without regard to case, a folder that cannot be read is skipped rather than failing the whole read, and the paths come back sorted by ordinal comparison, the order the options list keeps.

```csharp
public static System.Collections.Generic.List<string>? OpenBuildingSourcePaths(string? datasetKey, string? directory);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingSourcePaths(string,string).datasetKey'></a>

`datasetKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The dataset key the tray row fixed, or null\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.OpenBuildingSourcePaths(string,string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder to read, with all its sub\-folders\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The full paths of the matching files, or null when the folder is empty text or does not exist\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.OrtoDataAcquisitionCoverageResultsAsync(DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Threading.CancellationToken)'></a>

## Query\.OrtoDataAcquisitionCoverageResultsAsync\(OrtoDatasPostgreSQLConverter, IEnumerable\<int\>, CancellationToken\) Method

Asynchronously reads how far the acquisition\-date backfill has reached in each of the given county parts, from the database the backfill writes to\.

Read through the converter rather than the Web API on purpose: the backfill runs against the database its configuration names, and the coverage beside a county has to describe that same database. Through the API it would describe production even on a development machine, where the backfill writes elsewhere.

One grouped statement ([DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.GetAcquisitionCoveragesByCountyIdsAsync\(System\.Collections\.Generic\.IEnumerable\{System\.Int32\},System\.Int32,System\.Threading\.CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.ortodataspostgresqlconverter.getacquisitioncoveragesbycountyidsasync#digi-gis-postgresql-classes-ortodataspostgresqlconverter-getacquisitioncoveragesbycountyidsasync(system-collections-generic-ienumerable{system-int32}-system-int32-system-threading-cancellationtoken) 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter\.GetAcquisitionCoveragesByCountyIdsAsync\(System\.Collections\.Generic\.IEnumerable\{System\.Int32\},System\.Int32,System\.Threading\.CancellationToken\)')), bounded by [Timeout](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.OrtoDataAcquisitionCoverage.Timeout 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.OrtoDataAcquisitionCoverage\.Timeout'), which is also its command timeout. A part holding no series is absent from the result - a measured "nothing stored", not an unknown.

Never throws for a failed read and is not retried: a missing converter, a connection that cannot be opened, the timeout elapsing or a failing statement answer null. Only a cancellation through [cancellationToken](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.OrtoDataAcquisitionCoverageResultsAsync(DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Threading.CancellationToken).cancellationToken 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.OrtoDataAcquisitionCoverageResultsAsync\(DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter, System\.Collections\.Generic\.IEnumerable\<int\>, System\.Threading\.CancellationToken\)\.cancellationToken') is rethrown.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<int,DiGi.GIS.PostgreSQL.Classes.OrtoDataAcquisitionCoverageResult>?> OrtoDataAcquisitionCoverageResultsAsync(DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter? ortoDatasPostgreSQLConverter, System.Collections.Generic.IEnumerable<int>? countyIds, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.OrtoDataAcquisitionCoverageResultsAsync(DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Threading.CancellationToken).ortoDatasPostgreSQLConverter'></a>

`ortoDatasPostgreSQLConverter` [DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.ortodataspostgresqlconverter 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDatasPostgreSQLConverter')

The converter of the `orto_datas` table, which shares its database with `orto_data_acquisition`\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.OrtoDataAcquisitionCoverageResultsAsync(DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county part identifiers, one per part of a multi\-part county\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.OrtoDataAcquisitionCoverageResultsAsync(DiGi.GIS.PostgreSQL.Classes.OrtoDatasPostgreSQLConverter,System.Collections.Generic.IEnumerable_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Cancels the read, which also cancels the statement on the server\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDataAcquisitionCoverageResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.ortodataacquisitioncoverageresult 'DiGi\.GIS\.PostgreSQL\.Classes\.OrtoDataAcquisitionCoverageResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The coverage keyed by county part id, or null when it could not be read\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageFactors(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.PredictedYearBuiltRunResult_,System.Collections.Generic.IReadOnlyDictionary_int,long_)'></a>

## Query\.PredictedYearBuiltCoverageFactors\(IEnumerable\<PredictedYearBuiltRunResult\>, IReadOnlyDictionary\<int,long\>\) Method

Returns, per county part, the share of its buildings carrying a predicted year built\.

The share is the count of the part's <b>largest</b> run over its building count, never the sum of its runs. A run does not replace the one before it - a building keeps an entry per run - so county 5 carried 10 437 objects from an old run and 33 584 from the current one out of 33 687 buildings, and summing would read 131 %.

```csharp
public static System.Collections.Generic.Dictionary<int,double> PredictedYearBuiltCoverageFactors(System.Collections.Generic.IEnumerable<DiGi.GIS.PostgreSQL.Classes.PredictedYearBuiltRunResult?>? predictedYearBuiltRunResults, System.Collections.Generic.IReadOnlyDictionary<int,long>? building2DCounts);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageFactors(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.PredictedYearBuiltRunResult_,System.Collections.Generic.IReadOnlyDictionary_int,long_).predictedYearBuiltRunResults'></a>

`predictedYearBuiltRunResults` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.GIS\.PostgreSQL\.Classes\.PredictedYearBuiltRunResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.predictedyearbuiltrunresult 'DiGi\.GIS\.PostgreSQL\.Classes\.PredictedYearBuiltRunResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The prediction runs, as `predictedyearbuiltruns` returns them\. Null entries are ignored\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageFactors(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.PredictedYearBuiltRunResult_,System.Collections.Generic.IReadOnlyDictionary_int,long_).building2DCounts'></a>

`building2DCounts` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The building count of each county part, keyed by part id\.

#### Returns
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')  
The share keyed by part id, for every part that has a run and a positive building count \- a part without a count is left out rather than given a share it cannot have\. Empty when either input is null\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageFactorsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Threading.CancellationToken)'></a>

## Query\.PredictedYearBuiltCoverageFactorsAsync\(GISWebAPIManager, IEnumerable\<int\>, CancellationToken\) Method

Asynchronously reads, from the deployed Web API, the share of each county part's buildings carrying a predicted year built\.

Two requests whatever the number of parts, sent together: `yearbuiltdata/predictedyearbuiltruns` for the runs and `building2d/estimatedcountsbycountyids` for the building counts, the latter a planner estimate read in one catalogue query. Combined by [PredictedYearBuiltCoverageFactors\(IEnumerable&lt;PredictedYearBuiltRunResult&gt;, IReadOnlyDictionary&lt;int,long&gt;\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageFactors(System.Collections.Generic.IEnumerable_DiGi.GIS.PostgreSQL.Classes.PredictedYearBuiltRunResult_,System.Collections.Generic.IReadOnlyDictionary_int,long_) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.PredictedYearBuiltCoverageFactors\(System\.Collections\.Generic\.IEnumerable\<DiGi\.GIS\.PostgreSQL\.Classes\.PredictedYearBuiltRunResult\>, System\.Collections\.Generic\.IReadOnlyDictionary\<int,long\>\)').

Never throws for a failed read and is not retried: whatever goes wrong - an unreachable server, an error status, [CoverageTimeout](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.YearBuiltPrediction.CoverageTimeout 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.YearBuiltPrediction\.CoverageTimeout') elapsing, a body that does not parse - answers null, so a caller shows no marker rather than a false "not run". Only a cancellation through [cancellationToken](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageFactorsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Threading.CancellationToken).cancellationToken 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.PredictedYearBuiltCoverageFactorsAsync\(DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager, System\.Collections\.Generic\.IEnumerable\<int\>, System\.Threading\.CancellationToken\)\.cancellationToken') is rethrown.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<int,double>?> PredictedYearBuiltCoverageFactorsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager? gISWebAPIManager, System.Collections.Generic.IEnumerable<int>? countyIds, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageFactorsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Threading.CancellationToken).gISWebAPIManager'></a>

`gISWebAPIManager` [DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.webapi.classes.giswebapimanager 'DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager')

The manager that creates the HTTP clients\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageFactorsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county part identifiers, one per part of a multi\-part county\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageFactorsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Cancels both requests, which on the server cancels the queries behind them\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The share keyed by part id, or null when it could not be read\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageMarker(System.Nullable_double_)'></a>

## Query\.PredictedYearBuiltCoverageMarker\(Nullable\<double\>\) Method

Returns the marker shown after a county in the Year Built prediction options when its predicted coverage exceeds [CoverageMarkerThreshold](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.YearBuiltPrediction.CoverageMarkerThreshold 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.YearBuiltPrediction\.CoverageMarkerThreshold')\.

The text is built from the threshold, invariantly, so the two cannot drift apart and a Polish culture does not turn it into `(>10 %)`.

```csharp
public static string? PredictedYearBuiltCoverageMarker(System.Nullable<double> coverageFactor);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.PredictedYearBuiltCoverageMarker(System.Nullable_double_).coverageFactor'></a>

`coverageFactor` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The share of the county part's buildings carrying a predicted year built, as a fraction\. Null when it is not known\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
`(>10%)` when the factor strictly exceeds the threshold; null when it does not, when it is not a number, or when it is unknown \- no marker, never a false "not run"\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.References(string)'></a>

## Query\.References\(string\) Method

Reads the references a `building2d/referencesbycountyid` read answered with, as returned by [JsonResponseAsync\(this HttpClient, string, int, CancellationToken\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.JsonResponseAsync(thisSystem.Net.Http.HttpClient,string,int,System.Threading.CancellationToken) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.JsonResponseAsync\(this System\.Net\.Http\.HttpClient, string, int, System\.Threading\.CancellationToken\)')\.

No body - the 404 or 204 of a county part with no buildings - is no reference, so the result is empty; a body that is not a JSON array of strings is a failed read, so the result is null and never empty (DiGi.GIS.PostgreSQL.UI#51).

```csharp
public static System.Collections.Generic.List<string>? References(string? json);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.References(string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The response body\. This value can be null\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The references, empty when there is no body, or null when the body does not parse\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.RefreshedUserTokenStringAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,System.Threading.CancellationToken)'></a>

## Query\.RefreshedUserTokenStringAsync\(this GISWebAPIManager, string, CancellationToken\) Method

Exchanges a still valid session token for a new one at the user Web API \(`user/session/refresh`\), so a run longer than a token's hour keeps writing\.

The presented token stays valid until its own expiry; the new one starts an independent session. An expired or revoked token is refused with 401 and the user has to sign in again.

```csharp
public static System.Threading.Tasks.Task<string?> RefreshedUserTokenStringAsync(this DiGi.GIS.WebAPI.Classes.GISWebAPIManager? gISWebAPIManager, string? tokenString, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.RefreshedUserTokenStringAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,System.Threading.CancellationToken).gISWebAPIManager'></a>

`gISWebAPIManager` [DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.webapi.classes.giswebapimanager 'DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager')

The manager whose GIS client reaches the host\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.RefreshedUserTokenStringAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,System.Threading.CancellationToken).tokenString'></a>

`tokenString` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The current session token\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.RefreshedUserTokenStringAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result contains the new token, or null when the token is blank, was refused or the request failed\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.RenderRefusal(string,object[])'></a>

## Query\.RenderRefusal\(string, object\[\]\) Method

Renders a Serilog message template with its positional values into the plain text the task row shows, the same text Serilog writes to the log, so the refusal reason on the row and in the log stay word\-for\-word identical\.

The renderer is shared by every task that names a refusal on its row rather than kept per task: two copies of the token walk would be two places for the rendering rule to drift, and a drift costs nothing at compile time - only a row that no longer matches its own log line.

```csharp
internal static string RenderRefusal(string template, params object[] values);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.RenderRefusal(string,object[]).template'></a>

`template` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The Serilog message template, as it is handed to `Serilog.Modify.Log`\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.RenderRefusal(string,object[]).values'></a>

`values` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The positional values, in the order the template's property tokens appear\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The rendered text\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.SharedDataWriter(string)'></a>

## Query\.SharedDataWriter\(string\) Method

Reads whether the signed\-in account may write shared data out of the body the `user/shareddatawriter` route of `DiGi.User.WebAPI` answered with\.

Denies by default, the same rule the route answers with: a missing, blank or unparseable body, an object that carries no such value and a value that is not a boolean each answer false, so a body that cannot be understood is never read as a yes.

```csharp
public static bool SharedDataWriter(string? json);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.SharedDataWriter(string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The response body\. This value can be null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the body says the account may write shared data; otherwise, false\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.SharedDataWriterAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,System.Threading.CancellationToken)'></a>

## Query\.SharedDataWriterAsync\(this GISWebAPIManager, string, CancellationToken\) Method

Reads at the user Web API whether the signed\-in account may write shared data \(`DiGi.User.WebAPI``user/shareddatawriter`\), so a run can say so before it starts\.

Denies by default: a blank token, a client that cannot be built, a refused or unanswered request and a body that does not say true each answer false - the caller must never be told an account may store when that could not be established, which is the rule the route itself answers with. Only a cancellation through [cancellationToken](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.SharedDataWriterAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,System.Threading.CancellationToken).cancellationToken 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.SharedDataWriterAsync\(this DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager, string, System\.Threading\.CancellationToken\)\.cancellationToken') is rethrown.

```csharp
public static System.Threading.Tasks.Task<bool> SharedDataWriterAsync(this DiGi.GIS.WebAPI.Classes.GISWebAPIManager? gISWebAPIManager, string? tokenString, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.SharedDataWriterAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,System.Threading.CancellationToken).gISWebAPIManager'></a>

`gISWebAPIManager` [DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.webapi.classes.giswebapimanager 'DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager')

The manager whose GIS client reaches the host the user Web API shares with it\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.SharedDataWriterAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,System.Threading.CancellationToken).tokenString'></a>

`tokenString` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session token of the signed\-in account\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.SharedDataWriterAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result is true only when the route answered that the account may write shared data\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.SharedDataWriterMessage(string)'></a>

## Query\.SharedDataWriterMessage\(string\) Method

Builds the statement a solar solve shows before it starts for an account that may not store its result in the shared table\.

It is a statement, not a refusal: the run still computes and still shows its results, which are kept as a private workflow output for 90 days instead of being stored.

It never reads as if a trusted writer were checked less: the switch says who may store, not that a result is right, so the spot check is named as applying to every stored result, whoever stored it.

```csharp
public static string SharedDataWriterMessage(string? email);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.SharedDataWriterMessage(string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the signed\-in account\. A blank value is spoken of as this account rather than shown as an address\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The statement to show before the run starts\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.SolarContextDirectory(string)'></a>

## Query\.SolarContextDirectory\(string\) Method

Gets the folder the solar urban\-context export is offered by default: `reports/solar_context` beside this application's executable\.

The export refuses to run without a folder - there is no sensible location on a server it could pick on its own (DiGi.GIS.PostgreSQL#136) - so the dialog proposes this one. It is the deployed counterpart of `user files/reports`, the git-ignored place for generated reports, because the build flattens `user files` into the output root.

```csharp
public static string SolarContextDirectory(string? baseDirectory=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.SolarContextDirectory(string).baseDirectory'></a>

`baseDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory the folder is resolved against, or null to use this application's own output\. A test supplies one so the answer does not depend on where the test host runs\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The full path of the default folder\. It is not created here; the dialog creates it when it is accepted\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TerrainPointDensityResultsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Nullable_double_,System.Threading.CancellationToken)'></a>

## Query\.TerrainPointDensityResultsAsync\(GISWebAPIManager, IEnumerable\<int\>, Nullable\<double\>, CancellationToken\) Method

Asynchronously reads, from the deployed Web API, how densely each of the given county partitions is sampled with terrain points\.

The partitions are sent in batches of `WebAPI.Constants.Terrain.MaximumDensityCountyCount` to `terrain/densitiesbycountyids`, at most [MaxConcurrentRequests](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.TerrainPointDensity.MaxConcurrentRequests 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.TerrainPointDensity\.MaxConcurrentRequests') at a time, and the whole read is bounded by [Timeout](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.TerrainPointDensity.Timeout 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.TerrainPointDensity\.Timeout'), which is also sent as the server `commandtimeout`.

Never throws for a failed read and is not retried: an unreachable server, an error status, the timeout elapsing or a body that does not parse - in <b>any</b> batch - answers null. A partial result is not returned, because a county left out of it would read as one that was never measured (DiGi.GIS.PostgreSQL.UI#41). Only a cancellation through [cancellationToken](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.TerrainPointDensityResultsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Nullable_double_,System.Threading.CancellationToken).cancellationToken 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.TerrainPointDensityResultsAsync\(DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager, System\.Collections\.Generic\.IEnumerable\<int\>, System\.Nullable\<double\>, System\.Threading\.CancellationToken\)\.cancellationToken') is rethrown.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<int,DiGi.GIS.PostgreSQL.Classes.TerrainPointDensityResult>?> TerrainPointDensityResultsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager? gISWebAPIManager, System.Collections.Generic.IEnumerable<int>? countyIds, System.Nullable<double> gridSize, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.TerrainPointDensityResultsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Nullable_double_,System.Threading.CancellationToken).gISWebAPIManager'></a>

`gISWebAPIManager` [DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.webapi.classes.giswebapimanager 'DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager')

The manager that creates the HTTP client\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TerrainPointDensityResultsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Nullable_double_,System.Threading.CancellationToken).countyIds'></a>

`countyIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The county part identifiers, one per part of a multi\-part county\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TerrainPointDensityResultsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Nullable_double_,System.Threading.CancellationToken).gridSize'></a>

`gridSize` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The lattice spacing a sampling run used, in metres, which turns the density into a completeness\. Null, or not a positive finite number, leaves it out\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TerrainPointDensityResultsAsync(DiGi.GIS.WebAPI.Classes.GISWebAPIManager,System.Collections.Generic.IEnumerable_int_,System.Nullable_double_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Cancels every request, which on the server cancels the queries behind them\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.GIS\.PostgreSQL\.Classes\.TerrainPointDensityResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.classes.terrainpointdensityresult 'DiGi\.GIS\.PostgreSQL\.Classes\.TerrainPointDensityResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The densities keyed by part id, or null when they could not be read\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TokenExpiresAt(string)'></a>

## Query\.TokenExpiresAt\(string\) Method

Reads when a session token expires from its `exp` claim, without validating it \- the server does that; the client only needs to know when to renew it\.

```csharp
public static System.Nullable<System.DateTimeOffset> TokenExpiresAt(string? tokenString);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.TokenExpiresAt(string).tokenString'></a>

`tokenString` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The JWT\. This value can be null\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The expiry, or null when the value is not a three\-part JWT whose payload carries a numeric `exp`\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TokenString(string)'></a>

## Query\.TokenString\(string\) Method

Reads the session token out of the body a login or refresh of the user Web API answered with\.

Both answer an anonymous object, which ASP.NET Core writes camelCase (`{"token":"…"}`), so the property is matched without regard to case rather than against the spelling either side uses today.

```csharp
public static string? TokenString(string? json);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.TokenString(string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The response body\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The token, or null when the body is missing, is not an object or carries no non\-blank string token\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TryParseYOLOExclusionBoundingBoxes(string,System.Collections.Generic.List_DiGi.GIS.YOLO.UI.Classes.YOLOExclusionBoundingBox_,string)'></a>

## Query\.TryParseYOLOExclusionBoundingBoxes\(string, List\<YOLOExclusionBoundingBox\>, string\) Method

Parses the exclusion boxes typed in the training dialog: one EPSG:2180 box per line as `minX minY maxX maxY` \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\.UI\#39\)\.

The four numbers are separated by semicolons, tabs or spaces, so the `epsg2180_x1..y2` columns of the T30 area list paste in as they are. Numbers are read in invariant culture, which is why a comma is not a separator: under pl-PL it is the decimal mark, and reading it either way would silently move a box. Blank lines and lines starting with `#` are skipped. A line that does not hold exactly four finite numbers refuses the whole text and names its line number - one wrong box would leave a test area in the training set.

Corners are kept as typed: the exclusion test reads the area between them, so a pair given in either order names the same box.

```csharp
public static bool TryParseYOLOExclusionBoundingBoxes(string? text, out System.Collections.Generic.List<DiGi.GIS.YOLO.UI.Classes.YOLOExclusionBoundingBox>? yOLOExclusionBoundingBoxes, out string? reason);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.TryParseYOLOExclusionBoundingBoxes(string,System.Collections.Generic.List_DiGi.GIS.YOLO.UI.Classes.YOLOExclusionBoundingBox_,string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text of the box editor, or null\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TryParseYOLOExclusionBoundingBoxes(string,System.Collections.Generic.List_DiGi.GIS.YOLO.UI.Classes.YOLOExclusionBoundingBox_,string).yOLOExclusionBoundingBoxes'></a>

`yOLOExclusionBoundingBoxes` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOExclusionBoundingBox](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.classes.yoloexclusionboundingbox 'DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOExclusionBoundingBox')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The parsed boxes in line order \- empty for an empty text \- or null when the text is refused\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TryParseYOLOExclusionBoundingBoxes(string,System.Collections.Generic.List_DiGi.GIS.YOLO.UI.Classes.YOLOExclusionBoundingBox_,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reason the text is refused, or null when it is accepted\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when every non\-blank line is a box\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TryParseYOLOExclusionBuffer(string,double,string)'></a>

## Query\.TryParseYOLOExclusionBuffer\(string, double, string\) Method

Parses the exclusion buffer typed in the training dialog \- metres every exclusion box is grown by on every side \(DiGi\-Organization/DiGi\.GIS\.PostgreSQL\.UI\#39\)\.

Empty or whitespace means the class default, read from a fresh [DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingDatasetOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.yolo.ui.classes.yolotrainingdatasetoptions 'DiGi\.GIS\.YOLO\.UI\.Classes\.YOLOTrainingDatasetOptions') so the dialog never carries its own copy of the number. Anything else has to be a finite, non-negative number in invariant culture (a decimal point, never a comma), so the same text means the same buffer on every machine.

```csharp
public static bool TryParseYOLOExclusionBuffer(string? text, out double exclusionBuffer, out string? reason);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.TryParseYOLOExclusionBuffer(string,double,string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text of the buffer box, or null\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TryParseYOLOExclusionBuffer(string,double,string).exclusionBuffer'></a>

`exclusionBuffer` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The buffer in metres, or the class default when the text is empty; 0 when the text is refused\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.TryParseYOLOExclusionBuffer(string,double,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reason the text is refused, or null when it is accepted\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the text is empty or a usable buffer\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.UserSignInFilePath()'></a>

## Query\.UserSignInFilePath\(\) Method

Returns the path of the per\-user file that remembers the email of the last successful sign\-in: [UserSignInFile](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.FileName.UserSignInFile 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.FileName\.UserSignInFile') in [LocalApplicationData](DiGi.GIS.PostgreSQL.UI.Constants.md#DiGi.GIS.PostgreSQL.UI.Constants.DirectoryName.LocalApplicationData 'DiGi\.GIS\.PostgreSQL\.UI\.Constants\.DirectoryName\.LocalApplicationData') under the local application data folder of the Windows user\.

The file is read by [LastUserEmail\(string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Query.LastUserEmail(string) 'DiGi\.GIS\.PostgreSQL\.UI\.Query\.LastUserEmail\(string\)') and written by [WriteLastUserEmail\(string, string\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Modify.WriteLastUserEmail(string,string) 'DiGi\.GIS\.PostgreSQL\.UI\.Modify\.WriteLastUserEmail\(string, string\)'); whether it exists is not checked here.

```csharp
public static string? UserSignInFilePath();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The path of the file, or null when the Windows user has no local application data folder\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.UserTokenStringAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,string,System.Threading.CancellationToken)'></a>

## Query\.UserTokenStringAsync\(this GISWebAPIManager, string, string, CancellationToken\) Method

Signs a user in at the user Web API \(`user/login`, on the GIS Web API's host\) and answers the session token a write to the GIS Web API is authorized with\.

The body is `{"Email":…,"Password":…}` with the names `DiGi.User.Classes.UserLogin` declares, sent with a length rather than chunked. The password is used for this one request and never logged; the login answers 401 for every kind of refusal, so a refusal is not told apart here either (`Coding - WebAPI Contracts.md` §4).

```csharp
public static System.Threading.Tasks.Task<string?> UserTokenStringAsync(this DiGi.GIS.WebAPI.Classes.GISWebAPIManager? gISWebAPIManager, string? email, string? password, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.UserTokenStringAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,string,System.Threading.CancellationToken).gISWebAPIManager'></a>

`gISWebAPIManager` [DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.webapi.classes.giswebapimanager 'DiGi\.GIS\.WebAPI\.Classes\.GISWebAPIManager')

The manager whose GIS client reaches the host\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.UserTokenStringAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,string,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The user's email\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.UserTokenStringAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,string,System.Threading.CancellationToken).password'></a>

`password` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The user's password\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.UserTokenStringAsync(thisDiGi.GIS.WebAPI.Classes.GISWebAPIManager,string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to observe for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task whose result contains the session token, or null when an argument is blank, the credentials were refused or the request failed\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.YearBuiltPredictionConsoleAppPath(string,string)'></a>

## Query\.YearBuiltPredictionConsoleAppPath\(string, string\) Method

Finds the headless Year Built prediction runner this application hands a run to\.

The runner is a separate deployment unit rather than an assembly this application loads, because hosting the pipeline here would mean referencing the machine learning closure - about a gigabyte of native libraries against an application that publishes self-contained and single-file. The cost of that choice is that the executable has to be found rather than linked, which is what this answers.

Five candidates in order: the path given, then beside this application's own output, then the optional extensions folder inside it, then the runner's own folder beside this one's, then the runner's build output in a workspace checkout. The last is what makes the task runnable from a development machine without deploying anything.

A candidate that does not exist is not returned. A path that only looks resolved would be discovered as a failure to start a process, after the counties had been chosen and the imagery scoped.

```csharp
public static string? YearBuiltPredictionConsoleAppPath(string? path=null, string? baseDirectory=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Query.YearBuiltPredictionConsoleAppPath(string,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

An explicit path to the runner, or null to search the candidates below it\.

<a name='DiGi.GIS.PostgreSQL.UI.Query.YearBuiltPredictionConsoleAppPath(string,string).baseDirectory'></a>

`baseDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory the candidates are resolved against, or null to use this application's own output\. A test supplies one to probe a laid\-out folder without deploying\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The full path of an executable that exists, or null when none of the candidates does\.