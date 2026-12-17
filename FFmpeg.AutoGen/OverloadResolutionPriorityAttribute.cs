#if !NET9_0_OR_GREATER
namespace System.Runtime.CompilerServices;

/// <summary>
///     Polyfill for the attribute that ships with .NET 9. The C# 13+ compiler honors it by name, so the generated
///     string overloads win over their byte* twins when a caller passes null, on every target framework.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property, Inherited = false)]
internal sealed class OverloadResolutionPriorityAttribute(int priority) : Attribute
{
    public int Priority { get; } = priority;
}
#endif
