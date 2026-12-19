using System;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Builds the statement a solar solve shows before it starts for an account that may not store its result in the shared table.
        /// <para>It is a statement, not a refusal: the run still computes and still shows its results, which are kept as a private workflow output for 90 days instead of being stored.</para>
        /// <para>It never reads as if a trusted writer were checked less: the switch says who may store, not that a result is right, so the spot check is named as applying to every stored result, whoever stored it.</para>
        /// </summary>
        /// <param name="email">The email of the signed-in account. A blank value is spoken of as this account rather than shown as an address.</param>
        /// <returns>The statement to show before the run starts.</returns>
        public static string SharedDataWriterMessage(string? email)
        {
            string subject = string.IsNullOrWhiteSpace(email) ? "This account" : email;

            return string.Join(Environment.NewLine,
                $"{subject} may not store results in the shared table - 'May write shared data' is off for it.",
                string.Empty,
                "The run still computes and still shows its results: they are kept as a private workflow output for 90 days instead of being stored in the shared table.",
                string.Empty,
                "The switch says who may store, not that a result is right. Every stored result goes through the same spot check, whoever stored it.");
        }
    }
}
