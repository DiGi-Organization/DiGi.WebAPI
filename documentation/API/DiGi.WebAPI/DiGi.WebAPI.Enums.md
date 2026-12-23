#### [DiGi\.WebAPI](DiGi.WebAPI.Overview.md 'DiGi\.WebAPI\.Overview')

## DiGi\.WebAPI\.Enums Namespace
### Enums

<a name='DiGi.WebAPI.Enums.SessionValidity'></a>

## SessionValidity Enum

What the check of a session against the moment the sessions of its account became valid found \([SessionValidityStore](DiGi.WebAPI.Classes.md#DiGi.WebAPI.Classes.SessionValidityStore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')\)\.

Only [Valid](DiGi.WebAPI.Enums.md#DiGi.WebAPI.Enums.SessionValidity.Valid 'DiGi\.WebAPI\.Enums\.SessionValidity\.Valid') lets a request through, so every other value, the default included, denies. [Ended](DiGi.WebAPI.Enums.md#DiGi.WebAPI.Enums.SessionValidity.Ended 'DiGi\.WebAPI\.Enums\.SessionValidity\.Ended') and [Unavailable](DiGi.WebAPI.Enums.md#DiGi.WebAPI.Enums.SessionValidity.Unavailable 'DiGi\.WebAPI\.Enums\.SessionValidity\.Unavailable') stay apart so a host can answer a failed read differently from an ended session: the web pages take a 401 as a spent session and sign the user out (DiGi-Organization/DiGi.Node#33).

```csharp
public enum SessionValidity
```
### Fields

<a name='DiGi.WebAPI.Enums.SessionValidity.Undefined'></a>

`Undefined` 0

The session could not be judged: there is no source of the value, no e\-mail or no time\.

<a name='DiGi.WebAPI.Enums.SessionValidity.Valid'></a>

`Valid` 1

Nothing ended the session\.

<a name='DiGi.WebAPI.Enums.SessionValidity.Ended'></a>

`Ended` 2

The session is older than the moment the sessions of the account became valid\.

<a name='DiGi.WebAPI.Enums.SessionValidity.Unavailable'></a>

`Unavailable` 3

The value could not be read, so it is not known whether the session has ended\.