using DiGi.Core.Classes;
using System;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Remembers the email of a successful sign-in for this Windows user, so that the next <see cref="Windows.UserSignInWindow"/> opens with it filled in (<see cref="Query.LastUserEmail"/>). Only the email is written - never a password or a token.
        /// <para>Called after the sign-in succeeded rather than when the dialog was closed, so a mistyped email never replaces one that works. Remembering is a convenience: a file that cannot be written is logged as a warning and the run goes on.</para>
        /// </summary>
        /// <param name="email">The email to remember.</param>
        /// <param name="path">The file to write, or null for <see cref="Query.UserSignInFilePath"/>. Its folder is created when missing.</param>
        /// <returns>True when the email was written; false when it is blank, there is no file to write to or the write failed.</returns>
        public static bool WriteLastUserEmail(string? email, string? path = null)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            path ??= Query.UserSignInFilePath();
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            ConfigurationFile configurationFile = new();
            if (!configurationFile.Add(Constants.Names.UserSignInFile.Email, email!.Trim()))
            {
                return false;
            }

            try
            {
                string? directory = System.IO.Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                {
                    System.IO.Directory.CreateDirectory(directory);
                }

                return configurationFile.Write(path!);
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the email could not be remembered ({Message}) - it will have to be typed next time", nameof(WriteLastUserEmail), exception.Message);
                return false;
            }
        }
    }
}
