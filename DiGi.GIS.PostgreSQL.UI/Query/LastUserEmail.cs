using DiGi.Core.Classes;
using System;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Returns the email of the last successful sign-in of this Windows user, which <see cref="Windows.UserSignInWindow"/> is opened with so that only the password has to be typed.
        /// <para>Remembering is a convenience: a file that is missing, unreadable or holds no email gives null, and the window then asks for the email as before.</para>
        /// </summary>
        /// <param name="path">The file to read, or null for <see cref="UserSignInFilePath"/>.</param>
        /// <returns>The remembered email, trimmed, or null when there is none.</returns>
        public static string? LastUserEmail(string? path = null)
        {
            path ??= UserSignInFilePath();
            if (string.IsNullOrWhiteSpace(path) || !System.IO.File.Exists(path))
            {
                return null;
            }

            ConfigurationFile configurationFile = new();
            try
            {
                if (!configurationFile.Read(path!))
                {
                    return null;
                }
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the remembered email could not be read ({Message}) - it has to be typed", nameof(LastUserEmail), exception.Message);
                return null;
            }

            if (!configurationFile.TryGetValue(Constants.Names.UserSignInFile.Email, out string? email) || string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            return email!.Trim();
        }
    }
}
