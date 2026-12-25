#### [DiGi\.WebAPI](DiGi.WebAPI.Overview.md 'DiGi\.WebAPI\.Overview')

## DiGi\.WebAPI\.Constants Namespace
### Classes

<a name='DiGi.WebAPI.Constants.AccessTokenScope'></a>

## AccessTokenScope Class

The scopes a personal access token can be issued for \([IAccessTokenValidator](DiGi.WebAPI.Interfaces.md#DiGi.WebAPI.Interfaces.IAccessTokenValidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')\)\. A token holds exactly one\. A route that accepts personal access tokens names the scopes it takes; a token issued for any other scope is refused there\.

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

<a name='DiGi.WebAPI.Constants.AccessTokenScope.NodeRun'></a>

## AccessTokenScope\.NodeRun Field

Everything [NodeRead](DiGi.WebAPI.Constants.md#DiGi.WebAPI.Constants.AccessTokenScope.NodeRead 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRead') allows, and starting and cancelling the caller's jobs and workflows, asking for an estimate and stopping a run, each inside the account's AI permission rules \(DiGi\.Node documentation 04 §6\.1 and 19\)\.

A route that takes it for what [NodeRead](DiGi.WebAPI.Constants.md#DiGi.WebAPI.Constants.AccessTokenScope.NodeRead 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRead') allows names both scopes. A token of this scope lives at most 30 days.

```csharp
public const string NodeRun = "node.run";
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

<a name='DiGi.WebAPI.Constants.ClientAddress'></a>

## ClientAddress Class

The request header and the environment variables of the rule that decides which address a request is counted
against \([ClientAddress\(this HttpContext, ClientAddressOptions\)](DiGi.WebAPI.md#DiGi.WebAPI.Query.ClientAddress(thisMicrosoft.AspNetCore.Http.HttpContext,DiGi.WebAPI.Classes.ClientAddressOptions) 'DiGi\.WebAPI\.Query\.ClientAddress\(this Microsoft\.AspNetCore\.Http\.HttpContext, DiGi\.WebAPI\.Classes\.ClientAddressOptions\)')\), for every limit that is per address\.

```csharp
public static class ClientAddress
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ClientAddress
### Fields

<a name='DiGi.WebAPI.Constants.ClientAddress.HeaderName'></a>

## ClientAddress\.HeaderName Field

The request header in which a trusted relay names the browser it signed in for\. A header of our own,
because Cloudflare refuses a request that already carries `CF-Connecting-IP` \(403, error 1000\) and
sets that header itself to the relay's address \(DiGi\-Organization/DiGi\.User\.WebAPI\.UI\#18\)\.

```csharp
public const string HeaderName = "X-DiGi-Client-IP";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.WebAPI.Constants.ClientAddress.TrustedProxiesEnvironmentVariable'></a>

## ClientAddress\.TrustedProxiesEnvironmentVariable Field

The environment variable naming the peers whose `CF-Connecting-IP` header is accepted \- a comma
separated list of addresses, as they appear in `Connection.RemoteIpAddress`\. Unset or empty means
trust nobody, which is the default: the header of any other request is ignored and its own address is
counted\. It is an environment variable rather than a committed file because it holds real addresses of
the deployment \(DiGi\-Organization/DiGi\.User\.WebAPI\#6\)\.

```csharp
public const string TrustedProxiesEnvironmentVariable = "DIGI_TRUSTED_PROXIES";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.WebAPI.Constants.ClientAddress.TrustedRelaysEnvironmentVariable'></a>

## ClientAddress\.TrustedRelaysEnvironmentVariable Field

The environment variable naming the web servers whose relay passes the browser's address on in
[HeaderName](DiGi.WebAPI.Constants.md#DiGi.WebAPI.Constants.ClientAddress.HeaderName 'DiGi\.WebAPI\.Constants\.ClientAddress\.HeaderName') \- a comma separated list of addresses, as the service resolves them after
[TrustedProxiesEnvironmentVariable](DiGi.WebAPI.Constants.md#DiGi.WebAPI.Constants.ClientAddress.TrustedProxiesEnvironmentVariable 'DiGi\.WebAPI\.Constants\.ClientAddress\.TrustedProxiesEnvironmentVariable'): through Cloudflare, the public address the web
server's requests leave from\. Unset or empty means trust nobody, which is the default\. An address that is
also in [TrustedProxiesEnvironmentVariable](DiGi.WebAPI.Constants.md#DiGi.WebAPI.Constants.ClientAddress.TrustedProxiesEnvironmentVariable 'DiGi\.WebAPI\.Constants\.ClientAddress\.TrustedProxiesEnvironmentVariable') is never taken as a relay, so this needs the
proxy set: without it every public request resolves to the reverse proxy and no relay can be told apart
\(DiGi\-Organization/DiGi\.User\.WebAPI\.UI\#18\)\.

```csharp
public const string TrustedRelaysEnvironmentVariable = "DIGI_TRUSTED_RELAYS";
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

<a name='DiGi.WebAPI.Constants.Session'></a>

## Session Class

Holds constants describing user sessions that every extension shares, such as how long a sign\-in counts as fresh\.

```csharp
public static class Session
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Session
### Fields

<a name='DiGi.WebAPI.Constants.Session.FreshMinutes'></a>

## Session\.FreshMinutes Field

How long after the password was entered a session counts as fresh, in minutes\. Changes that could hand the account's data or money to somebody else need a fresh session \([IsSessionFresh\(this ClaimsPrincipal, int, Nullable&lt;DateTimeOffset&gt;\)](DiGi.WebAPI.md#DiGi.WebAPI.Query.IsSessionFresh(thisSystem.Security.Claims.ClaimsPrincipal,int,System.Nullable_System.DateTimeOffset_) 'DiGi\.WebAPI\.Query\.IsSessionFresh\(this System\.Security\.Claims\.ClaimsPrincipal, int, System\.Nullable\<System\.DateTimeOffset\>\)')\)\. Moved here from `DiGi.User.WebAPI` so the extensions of the user web API can be used without referencing it \(DiGi\-Organization/DiGi\.Node\#6\)\.

```csharp
public const int FreshMinutes = 60;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.WebAPI.Constants.Session.RevocationRetentionSeconds'></a>

## Session\.RevocationRetentionSeconds Field

For how long past the expiry of a revoked token its revocation is kept, in seconds \([TokenRevocationStore](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.TokenRevocationStore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')\)\. A lifetime check accepts an expired token within its clock skew, 300 seconds unless a host sets another, so a revocation dropped at the expiry would bring a logged out session back\. The minute on top covers the time between that check and the question to the store\. A validator that sets a longer skew has to stay below this value\.

```csharp
public const int RevocationRetentionSeconds = 360;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.WebAPI.Constants.Session.ValidFromMemorySeconds'></a>

## Session\.ValidFromMemorySeconds Field

For how long a running host remembers when the sessions of an account became valid, in seconds \([SessionValidityStore](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.SessionValidityStore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')\)\. A change made directly in the database is therefore seen within this time \(DiGi\-Organization/DiGi\.WebAPI\#7\)\.

```csharp
public const int ValidFromMemorySeconds = 60;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')