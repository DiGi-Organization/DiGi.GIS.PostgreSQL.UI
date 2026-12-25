#### [DiGi\.GIS\.PostgreSQL\.UI](DiGi.GIS.PostgreSQL.UI.Overview.md 'DiGi\.GIS\.PostgreSQL\.UI\.Overview')

## DiGi\.GIS\.PostgreSQL\.UI\.Controls Namespace
### Classes

<a name='DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl'></a>

## NodeAdminControl Class

The "DiGi Node" page of the tray \(DiGi\.GIS\.PostgreSQL\.UI\#81, DiGi\.Node D92\): machines, jobs, alarms, packages and settings of the node service, and the actions of the operator\.

Everything is read and done through the `node/admin/` routes; the page never opens a database. Every action asks for a reason behind a confirmation.

```csharp
public class NodeAdminControl : System.Windows.Controls.UserControl, System.Windows.Markup.IComponentConnector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.DependencyObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.dependencyobject 'System\.Windows\.DependencyObject') → [System\.Windows\.Media\.Visual](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.visual 'System\.Windows\.Media\.Visual') → [System\.Windows\.UIElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement 'System\.Windows\.UIElement') → [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement') → [System\.Windows\.Controls\.Control](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.control 'System\.Windows\.Controls\.Control') → [System\.Windows\.Controls\.ContentControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contentcontrol 'System\.Windows\.Controls\.ContentControl') → [System\.Windows\.Controls\.UserControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.usercontrol 'System\.Windows\.Controls\.UserControl') → NodeAdminControl

Implements [System\.Windows\.Markup\.IComponentConnector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector 'System\.Windows\.Markup\.IComponentConnector')
### Constructors

<a name='DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl.NodeAdminControl()'></a>

## NodeAdminControl\(\) Constructor

Initializes a new instance of the [NodeAdminControl](DiGi.GIS.PostgreSQL.UI.Controls.md#DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl 'DiGi\.GIS\.PostgreSQL\.UI\.Controls\.NodeAdminControl') class\. Nothing is read until [SetHttpClient\(HttpClient\)](DiGi.GIS.PostgreSQL.UI.Controls.md#DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl.SetHttpClient(System.Net.Http.HttpClient) 'DiGi\.GIS\.PostgreSQL\.UI\.Controls\.NodeAdminControl\.SetHttpClient\(System\.Net\.Http\.HttpClient\)') gave it a client\.

```csharp
public NodeAdminControl();
```
### Properties

<a name='DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl.IsBusy'></a>

## NodeAdminControl\.IsBusy Property

Gets the answer whether a read or an action is under way\.

```csharp
public bool IsBusy { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl.ReasonPrompt'></a>

## NodeAdminControl\.ReasonPrompt Property

Gets or sets the question for a reason: it takes the title and what will happen, and returns the reason, or null when the operator gave up\. Null asks in [NodeAdminReasonWindow](DiGi.GIS.PostgreSQL.UI.Windows.md#DiGi.GIS.PostgreSQL.UI.Windows.NodeAdminReasonWindow 'DiGi\.GIS\.PostgreSQL\.UI\.Windows\.NodeAdminReasonWindow')\.

```csharp
public System.Func<string,string,string?>? ReasonPrompt { get; set; }
```

#### Property Value
[System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')
### Methods

<a name='DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl.InitializeComponent()'></a>

## NodeAdminControl\.InitializeComponent\(\) Method

InitializeComponent

```csharp
public void InitializeComponent();
```

Implements [InitializeComponent\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector.initializecomponent 'System\.Windows\.Markup\.IComponentConnector\.InitializeComponent')

<a name='DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl.RefreshAsync(string)'></a>

## NodeAdminControl\.RefreshAsync\(string\) Method

Reads every list again\.

```csharp
public System.Threading.Tasks.Task RefreshAsync(string? message=null);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl.RefreshAsync(string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What to say first, such as the result of an action\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
The task\.

<a name='DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl.SetHttpClient(System.Net.Http.HttpClient)'></a>

## NodeAdminControl\.SetHttpClient\(HttpClient\) Method

Sets the client of the operator routes\.

```csharp
public void SetHttpClient(System.Net.Http.HttpClient? httpClient);
```
#### Parameters

<a name='DiGi.GIS.PostgreSQL.UI.Controls.NodeAdminControl.SetHttpClient(System.Net.Http.HttpClient).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client of [HttpClient\_NodeAdmin\(NodeAdminClientConfigurationFile, HttpMessageHandler\)](DiGi.GIS.PostgreSQL.UI.md#DiGi.GIS.PostgreSQL.UI.Create.HttpClient_NodeAdmin(DiGi.GIS.PostgreSQL.UI.Classes.NodeAdminClientConfigurationFile,System.Net.Http.HttpMessageHandler) 'DiGi\.GIS\.PostgreSQL\.UI\.Create\.HttpClient\_NodeAdmin\(DiGi\.GIS\.PostgreSQL\.UI\.Classes\.NodeAdminClientConfigurationFile, System\.Net\.Http\.HttpMessageHandler\)'), or null when the connection is not set up\.