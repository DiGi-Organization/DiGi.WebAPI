#### [DiGi\.WebAPI](DiGi.WebAPI.Overview.md 'DiGi\.WebAPI\.Overview')

## DiGi\.WebAPI\.Interfaces Namespace
### Interfaces

<a name='DiGi.WebAPI.Interfaces.IAccessTokenValidator'></a>

## IAccessTokenValidator Interface

Resolves a personal access token \- the long\-lived, revocable, scope\-limited credential of a user \- to the email of its owner, or to the owner together with the token itself\.

The user extension registers the implementation; an extension that accepts personal access tokens on a route takes it as an optional constructor argument, so a host without the user extension simply accepts none (deny by default). A personal access token is opaque, not a JWT: the session pipeline (`[Authorize]`) never accepts one, so a token can only reach the routes that ask for it here, for the scope they name.

```csharp
public interface IAccessTokenValidator
```
### Methods

<a name='DiGi.WebAPI.Interfaces.IAccessTokenValidator.EmailAsync(string,string,System.Threading.CancellationToken)'></a>

## IAccessTokenValidator\.EmailAsync\(string, string, CancellationToken\) Method

Resolves the personal access token in an `Authorization: Bearer` header to the email of its owner, for one scope\.

```csharp
System.Threading.Tasks.Task<string?> EmailAsync(string? authorizationHeader, string scope, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.WebAPI.Interfaces.IAccessTokenValidator.EmailAsync(string,string,System.Threading.CancellationToken).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

<a name='DiGi.WebAPI.Interfaces.IAccessTokenValidator.EmailAsync(string,string,System.Threading.CancellationToken).scope'></a>

`scope` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The scope the calling route requires; a token issued for another scope is refused\.

<a name='DiGi.WebAPI.Interfaces.IAccessTokenValidator.EmailAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The owner's email, or null when the header holds no personal access token, or the token is unknown, expired, revoked or issued for another scope\.

<a name='DiGi.WebAPI.Interfaces.IAccessTokenValidator.IdentityAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,System.Threading.CancellationToken)'></a>

## IAccessTokenValidator\.IdentityAsync\(string, IReadOnlyCollection\<string\>, CancellationToken\) Method

Resolves the personal access token in an `Authorization: Bearer` header to its owner and to the token itself, for a route that takes more than one scope or that has to know which token called\.

```csharp
System.Threading.Tasks.Task<DiGi.WebAPI.Classes.AccessTokenIdentity?> IdentityAsync(string? authorizationHeader, System.Collections.Generic.IReadOnlyCollection<string> scopes, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.WebAPI.Interfaces.IAccessTokenValidator.IdentityAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,System.Threading.CancellationToken).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

<a name='DiGi.WebAPI.Interfaces.IAccessTokenValidator.IdentityAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,System.Threading.CancellationToken).scopes'></a>

`scopes` [System\.Collections\.Generic\.IReadOnlyCollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')

The scopes the calling route accepts; a token issued for none of them is refused\.

<a name='DiGi.WebAPI.Interfaces.IAccessTokenValidator.IdentityAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[AccessTokenIdentity](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.AccessTokenIdentity 'DiGi\.WebAPI\.Classes\.AccessTokenIdentity')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The identity, or null when the header holds no personal access token, or the token is unknown, expired, revoked or issued for none of the accepted scopes\.

<a name='DiGi.WebAPI.Interfaces.ISessionsValidFromProvider'></a>

## ISessionsValidFromProvider Interface

Reads from when the sessions of an account are valid \(`users.sessions_valid_from`\)\. It is the only way [SessionValidityStore](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.SessionValidityStore 'DiGi\.WebAPI\.Classes\.SessionValidityStore') gets the value: this library does not read the user database \(DiGi\-Organization/DiGi\.WebAPI\#7\)\.

A host that keeps the accounts implements it and registers it beside the store.

```csharp
public interface ISessionsValidFromProvider
```
### Methods

<a name='DiGi.WebAPI.Interfaces.ISessionsValidFromProvider.SessionsValidFromAsync(string,System.Threading.CancellationToken)'></a>

## ISessionsValidFromProvider\.SessionsValidFromAsync\(string, CancellationToken\) Method

Reads from when the sessions of one account are valid\.

<b>Null means that no session is ended</b>: the account has no value, as one that never changed its password. An implementation that could not read the value - an unreachable database, or no connection data at all - has to <b>throw</b> instead, because a null would let every session of the account through.

```csharp
System.Threading.Tasks.Task<System.Nullable<System.DateTimeOffset>> SessionsValidFromAsync(string email, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.WebAPI.Interfaces.ISessionsValidFromProvider.SessionsValidFromAsync(string,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The e\-mail of the account\.

<a name='DiGi.WebAPI.Interfaces.ISessionsValidFromProvider.SessionsValidFromAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The moment a session of the account must not be older than, or null when no moment ends them\.

<a name='DiGi.WebAPI.Interfaces.IWebAPIController'></a>

## IWebAPIController Interface

Defines the base contract for all WebAPI controllers\.

```csharp
public interface IWebAPIController : DiGi.WebAPI.Interfaces.IWebAPIObject, DiGi.Core.Interfaces.IObject
```

Derived  
↳ [WebAPIController](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.WebAPIController 'DiGi\.WebAPI\.Classes\.WebAPIController')

Implements [IWebAPIObject](DiGi.WebAPI.Interfaces.md#DiGi.WebAPI.Interfaces.IWebAPIObject 'DiGi\.WebAPI\.Interfaces\.IWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')

<a name='DiGi.WebAPI.Interfaces.IWebAPIDocumentFilter'></a>

## IWebAPIDocumentFilter Interface

Defines a filter that can be used to modify the generated Swagger document\.

```csharp
public interface IWebAPIDocumentFilter : Swashbuckle.AspNetCore.SwaggerGen.IDocumentFilter
```

Implements [Swashbuckle\.AspNetCore\.SwaggerGen\.IDocumentFilter](https://learn.microsoft.com/en-us/dotnet/api/swashbuckle.aspnetcore.swaggergen.idocumentfilter 'Swashbuckle\.AspNetCore\.SwaggerGen\.IDocumentFilter')

<a name='DiGi.WebAPI.Interfaces.IWebAPIGuidObject'></a>

## IWebAPIGuidObject Interface

Defines the contract for WebAPI objects that support GUID identification and serialization\.

```csharp
public interface IWebAPIGuidObject : DiGi.Core.Interfaces.IGuidObject, DiGi.Core.Interfaces.IUniqueObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject, DiGi.Core.Interfaces.IObject, DiGi.WebAPI.Interfaces.IWebAPISerializableObject, DiGi.WebAPI.Interfaces.IWebAPIObject
```

Derived  
↳ [SecurityKey](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.SecurityKey 'DiGi\.WebAPI\.Classes\.SecurityKey')

Implements [DiGi\.Core\.Interfaces\.IGuidObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iguidobject 'DiGi\.Core\.Interfaces\.IGuidObject'), [DiGi\.Core\.Interfaces\.IUniqueObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iuniqueobject 'DiGi\.Core\.Interfaces\.IUniqueObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [IWebAPISerializableObject](DiGi.WebAPI.Interfaces.md#DiGi.WebAPI.Interfaces.IWebAPISerializableObject 'DiGi\.WebAPI\.Interfaces\.IWebAPISerializableObject'), [IWebAPIObject](DiGi.WebAPI.Interfaces.md#DiGi.WebAPI.Interfaces.IWebAPIObject 'DiGi\.WebAPI\.Interfaces\.IWebAPIObject')

<a name='DiGi.WebAPI.Interfaces.IWebAPIObject'></a>

## IWebAPIObject Interface

Defines the base contract for all WebAPI serializable objects\.

```csharp
public interface IWebAPIObject : DiGi.Core.Interfaces.IObject
```

Derived  
↳ [AssemblyInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.AssemblyInformation 'DiGi\.WebAPI\.Classes\.AssemblyInformation')  
↳ [ControllerInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.ControllerInformation 'DiGi\.WebAPI\.Classes\.ControllerInformation')  
↳ [DiagnosticsConfiguration](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.DiagnosticsConfiguration 'DiGi\.WebAPI\.Classes\.DiagnosticsConfiguration')  
↳ [EndpointInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.EndpointInformation 'DiGi\.WebAPI\.Classes\.EndpointInformation')  
↳ [EndpointParameterInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.EndpointParameterInformation 'DiGi\.WebAPI\.Classes\.EndpointParameterInformation')  
↳ [ExtensionVersionInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.ExtensionVersionInformation 'DiGi\.WebAPI\.Classes\.ExtensionVersionInformation')  
↳ [SecurityKey](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.SecurityKey 'DiGi\.WebAPI\.Classes\.SecurityKey')  
↳ [ServiceHealthInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.ServiceHealthInformation 'DiGi\.WebAPI\.Classes\.ServiceHealthInformation')  
↳ [SystemInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.SystemInformation 'DiGi\.WebAPI\.Classes\.SystemInformation')  
↳ [VersionInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.VersionInformation 'DiGi\.WebAPI\.Classes\.VersionInformation')  
↳ [WebAPIController](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.WebAPIController 'DiGi\.WebAPI\.Classes\.WebAPIController')  
↳ [IWebAPIController](DiGi.WebAPI.Interfaces.md#DiGi.WebAPI.Interfaces.IWebAPIController 'DiGi\.WebAPI\.Interfaces\.IWebAPIController')  
↳ [IWebAPIGuidObject](DiGi.WebAPI.Interfaces.md#DiGi.WebAPI.Interfaces.IWebAPIGuidObject 'DiGi\.WebAPI\.Interfaces\.IWebAPIGuidObject')  
↳ [IWebAPISerializableObject](DiGi.WebAPI.Interfaces.md#DiGi.WebAPI.Interfaces.IWebAPISerializableObject 'DiGi\.WebAPI\.Interfaces\.IWebAPISerializableObject')

Implements [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')

<a name='DiGi.WebAPI.Interfaces.IWebAPISchemaFilter'></a>

## IWebAPISchemaFilter Interface

Defines a filter for modifying the OpenAPI schema generated by Swagger\.

```csharp
public interface IWebAPISchemaFilter : Swashbuckle.AspNetCore.SwaggerGen.ISchemaFilter
```

Implements [Swashbuckle\.AspNetCore\.SwaggerGen\.ISchemaFilter](https://learn.microsoft.com/en-us/dotnet/api/swashbuckle.aspnetcore.swaggergen.ischemafilter 'Swashbuckle\.AspNetCore\.SwaggerGen\.ISchemaFilter')

<a name='DiGi.WebAPI.Interfaces.IWebAPISerializableObject'></a>

## IWebAPISerializableObject Interface

Defines the contract for WebAPI objects that support serialization\.

```csharp
public interface IWebAPISerializableObject : DiGi.WebAPI.Interfaces.IWebAPIObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Derived  
↳ [AssemblyInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.AssemblyInformation 'DiGi\.WebAPI\.Classes\.AssemblyInformation')  
↳ [ControllerInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.ControllerInformation 'DiGi\.WebAPI\.Classes\.ControllerInformation')  
↳ [DiagnosticsConfiguration](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.DiagnosticsConfiguration 'DiGi\.WebAPI\.Classes\.DiagnosticsConfiguration')  
↳ [EndpointInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.EndpointInformation 'DiGi\.WebAPI\.Classes\.EndpointInformation')  
↳ [EndpointParameterInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.EndpointParameterInformation 'DiGi\.WebAPI\.Classes\.EndpointParameterInformation')  
↳ [ExtensionVersionInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.ExtensionVersionInformation 'DiGi\.WebAPI\.Classes\.ExtensionVersionInformation')  
↳ [SecurityKey](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.SecurityKey 'DiGi\.WebAPI\.Classes\.SecurityKey')  
↳ [ServiceHealthInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.ServiceHealthInformation 'DiGi\.WebAPI\.Classes\.ServiceHealthInformation')  
↳ [SystemInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.SystemInformation 'DiGi\.WebAPI\.Classes\.SystemInformation')  
↳ [VersionInformation](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.VersionInformation 'DiGi\.WebAPI\.Classes\.VersionInformation')  
↳ [IWebAPIGuidObject](DiGi.WebAPI.Interfaces.md#DiGi.WebAPI.Interfaces.IWebAPIGuidObject 'DiGi\.WebAPI\.Interfaces\.IWebAPIGuidObject')

Implements [IWebAPIObject](DiGi.WebAPI.Interfaces.md#DiGi.WebAPI.Interfaces.IWebAPIObject 'DiGi\.WebAPI\.Interfaces\.IWebAPIObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')