using System;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Builds the statement shown in place of a solar solve whose only output is the shared table, for an account that may not store there.
        /// <para>The answer it follows is fail-closed, so it names both reasons: the switch is off, or it could not be read.</para>
        /// <para>It never reads as if a trusted writer were checked less: the switch says who may store, not that a result is right, so the spot check is named as applying to every stored result, whoever stored it.</para>
        /// </summary>
        /// <param name="email">The email of the signed-in account. A blank value is spoken of as this account rather than shown as an address.</param>
        /// <returns>The statement to show.</returns>
        public static string SharedDataWriterMessage(string? email)
        {
            string subject = string.IsNullOrWhiteSpace(email) ? "This account" : email;

            return string.Join(Environment.NewLine,
                $"{subject} may not store results in the shared table, so the solve was not started.",
                string.Empty,
                "'May write shared data' is off for the account, or it could not be read. This run only produces stored results, so every write would be refused.",
                string.Empty,
                "The switch says who may store, not that a result is right. Every stored result goes through the same spot check, whoever stored it.");
        }
    }
}
