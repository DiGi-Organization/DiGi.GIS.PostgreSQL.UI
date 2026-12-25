namespace DiGi.GIS.PostgreSQL.UI.Classes
{
    /// <summary>
    /// What an operator route answered.
    /// </summary>
    public class NodeAdminResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminResponse"/> class.
        /// </summary>
        /// <param name="succeeded">True when the server answered with a success status.</param>
        /// <param name="json">The body of a successful answer.</param>
        /// <param name="message">What went wrong, for the operator.</param>
        public NodeAdminResponse(bool succeeded, string? json, string? message)
        {
            Succeeded = succeeded;
            Json = json;
            Message = message;
        }

        /// <summary>
        /// Gets the answer whether the server answered with a success status.
        /// </summary>
        public bool Succeeded { get; }

        /// <summary>
        /// Gets the body of a successful answer.
        /// </summary>
        public string? Json { get; }

        /// <summary>
        /// Gets what went wrong, for the operator; null after a success.
        /// </summary>
        public string? Message { get; }
    }
}
