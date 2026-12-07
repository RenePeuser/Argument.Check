#if !DEBUG
using System.Diagnostics;
#endif
using System.Runtime.CompilerServices;

namespace Argument.Check
{
    /// <summary>Provides a set of static methods to validate your arguments.</summary>
    public partial class Throw
    {
        /// <summary>Throws an <see cref="ArgumentNullException" />, when the given nullable value type has no value.</summary>
        /// <param name="argument">The argument, which has to be checked.</param>
        /// <param name="argumentName">The argument name will be automatically detected by the <see cref="CallerArgumentExpressionAttribute"/>, so please do not enter any name, otherwise you will got the wrong parameter name.</param>
        /// <typeparam name="T">The underlying value type of the argument, e.g. <see cref="Guid"/> for a <see cref="Nullable{T}"/> of it.</typeparam>
        /// <returns>The value of the given argument, which was checked.</returns>
        /// <exception cref="ArgumentNullException">The exception, which will be thrown, if the argument has no value.</exception>
#if !DEBUG
        [DebuggerHidden]
#endif
        public static T IfNull<T>(T? argument, [CallerArgumentExpression(nameof(argument))] string argumentName = "") where T : struct
        {
            if (argument is { } value)
            {
                return value;
            }

            ThrowHelpers.ArgumentNull(argumentName);

            return default;
        }
    }
}
