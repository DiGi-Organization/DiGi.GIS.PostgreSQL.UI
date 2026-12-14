using System;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Returns the path of the per-user file that remembers the email of the last successful sign-in: <see cref="Constants.FileName.UserSignInFile"/> in <see cref="Constants.DirectoryName.LocalApplicationData"/> under the local application data folder of the Windows user.
        /// <para>The file is read by <see cref="LastUserEmail"/> and written by <see cref="Modify.WriteLastUserEmail"/>; whether it exists is not checked here.</para>
        /// </summary>
        /// <returns>The path of the file, or null when the Windows user has no local application data folder.</returns>
        public static string? UserSignInFilePath()
        {
            string directory = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrWhiteSpace(directory))
            {
                return null;
            }

            return System.IO.Path.Combine(directory, Constants.DirectoryName.LocalApplicationData, Constants.FileName.UserSignInFile);
        }
    }
}
