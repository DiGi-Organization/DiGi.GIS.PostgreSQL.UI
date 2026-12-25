using DiGi.GIS.PostgreSQL.UI.Interfaces;
using DiGi.Node.Enums;

namespace DiGi.GIS.PostgreSQL.UI.Classes
{
    /// <summary>
    /// One line of the Settings list: what the server says about a setting, with its meaning and the levels it may be set at.
    /// </summary>
    public class NodeAdminSettingRow : IGISPostgreSQLUIObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminSettingRow"/> class.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="description">What the setting means.</param>
        /// <param name="unit">The unit of the value.</param>
        /// <param name="defaultValue">The value that counts when nobody stored one.</param>
        /// <param name="range">The smallest and the largest value.</param>
        /// <param name="platformValue">The stored value for everybody, or null.</param>
        /// <param name="accountValue">The stored value for the account, or null.</param>
        /// <param name="value">The value that counts.</param>
        /// <param name="source">Where the value that counts comes from.</param>
        /// <param name="usage">What the account uses of the limit, or null.</param>
        /// <param name="isPlatformSettable">The answer whether the operator sets it for everybody.</param>
        /// <param name="isAccountSettable">The answer whether the operator sets it for one account.</param>
        public NodeAdminSettingRow(
            string? key,
            string? description,
            string? unit,
            long defaultValue,
            string range,
            long? platformValue,
            long? accountValue,
            long value,
            NodeSettingSource source,
            long? usage,
            bool isPlatformSettable,
            bool isAccountSettable)
        {
            Key = key;
            Description = description;
            Unit = unit;
            DefaultValue = defaultValue;
            Range = range;
            PlatformValue = platformValue;
            AccountValue = accountValue;
            Value = value;
            Source = source;
            Usage = usage;
            IsPlatformSettable = isPlatformSettable;
            IsAccountSettable = isAccountSettable;
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        public string? Key { get; }

        /// <summary>
        /// Gets what the setting means.
        /// </summary>
        public string? Description { get; }

        /// <summary>
        /// Gets the unit of the value.
        /// </summary>
        public string? Unit { get; }

        /// <summary>
        /// Gets the value that counts when nobody stored one.
        /// </summary>
        public long DefaultValue { get; }

        /// <summary>
        /// Gets the smallest and the largest value.
        /// </summary>
        public string Range { get; }

        /// <summary>
        /// Gets the stored value for everybody, or null.
        /// </summary>
        public long? PlatformValue { get; }

        /// <summary>
        /// Gets the stored value for the account, or null.
        /// </summary>
        public long? AccountValue { get; }

        /// <summary>
        /// Gets the value that counts.
        /// </summary>
        public long Value { get; }

        /// <summary>
        /// Gets where the value that counts comes from.
        /// </summary>
        public NodeSettingSource Source { get; }

        /// <summary>
        /// Gets what the account uses of the limit, or null.
        /// </summary>
        public long? Usage { get; }

        /// <summary>
        /// Gets the answer whether the operator sets it for everybody.
        /// </summary>
        public bool IsPlatformSettable { get; }

        /// <summary>
        /// Gets the answer whether the operator sets it for one account.
        /// </summary>
        public bool IsAccountSettable { get; }
    }
}
