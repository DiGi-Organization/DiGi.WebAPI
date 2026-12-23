using System.ComponentModel;

namespace DiGi.WebAPI.Enums
{
    /// <summary>
    /// What the check of a session against the moment the sessions of its account became valid found (<see cref="Classes.SessionValidityStore"/>).
    /// <para>Only <see cref="Valid"/> lets a request through, so every other value, the default included, denies. <see cref="Ended"/> and <see cref="Unavailable"/> stay apart so a host can answer a failed read differently from an ended session: the web pages take a 401 as a spent session and sign the user out (DiGi-Organization/DiGi.Node#33).</para>
    /// </summary>
    public enum SessionValidity
    {
        /// <summary>
        /// The session could not be judged: there is no source of the value, no e-mail or no time.
        /// </summary>
        [Description("Undefined")] Undefined,

        /// <summary>
        /// Nothing ended the session.
        /// </summary>
        [Description("Valid")] Valid,

        /// <summary>
        /// The session is older than the moment the sessions of the account became valid.
        /// </summary>
        [Description("Ended")] Ended,

        /// <summary>
        /// The value could not be read, so it is not known whether the session has ended.
        /// </summary>
        [Description("Unavailable")] Unavailable,
    }
}
