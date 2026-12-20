#### [DiGi\.WebAPI](DiGi.WebAPI.Overview.md 'DiGi\.WebAPI\.Overview')

## DiGi\.WebAPI\.Constants Namespace
### Classes

<a name='DiGi.WebAPI.Constants.AccessTokenScope'></a>

## AccessTokenScope Class

The scopes a personal access token can be issued for \([IAccessTokenValidator](DiGi.WebAPI.Interfaces.md#DiGi.WebAPI.Interfaces.IAccessTokenValidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')\)\. A route that accepts personal access tokens names exactly one of them; a token issued for any other scope is refused there\.

The values are stored with every token, so a scope is only ever added, never renamed.

```csharp
public static class AccessTokenScope
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AccessTokenScope
### Fields

<a name='DiGi.WebAPI.Constants.AccessTokenScope.NodeRead'></a>

## AccessTokenScope\.NodeRead Field

Read access to the caller's machines, their specification, fit, jobs and events, without events of severity `Security`; artifacts, map values, changed\-result overviews and every change of a setup stay session only\.

The phase 1 read routes of the node protocol: `node/user/nodes`, `node/user/nodes/{id}/fit`, `node/user/packages`, `node/user/packages/{id}/fit`, `node/user/jobs`, `node/user/jobs/{id}`, `node/user/events` (DiGi.Node documentation 04 §6.1, D115).

```csharp
public const string NodeRead = "node.read";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.WebAPI.Constants.AccessTokenScope.OrtoAreaRead'></a>

## AccessTokenScope\.OrtoAreaRead Field

Read access to the full\-interpretation test areas and their label export \(`gis/ortoarea/areas`, `gis/ortoarea/labelsexport`\)\.

```csharp
public const string OrtoAreaRead = "gis.ortoarea.read";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.WebAPI.Constants.FileName'></a>

## FileName Class

Holds standard file name constants used across the WebAPI library\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.WebAPI.Constants.FileName.WebAPI_Diagnostics'></a>

## FileName\.WebAPI\_Diagnostics Field

The file name of the WebAPI diagnostics configuration file\.

```csharp
public const string WebAPI_Diagnostics = "WebAPI_Diagnostics.conf";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')