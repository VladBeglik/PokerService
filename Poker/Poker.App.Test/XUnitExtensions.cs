using System.Linq.Expressions;
using System.Reflection;

namespace Poker.App.Test;

public static class XUnitExtensions
{
    public static T? StaticMethod<T>(Type classType, string methodName, object[] callParams)
    {
        var methodList = classType
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Static);

        if (methodList is null || !methodList.Any())
            throw new EntryPointNotFoundException();

        var method = methodList.First(x => x.Name == methodName && !x.IsPublic && x.GetParameters().Length == callParams.Length);

        var output = (T?)method.Invoke(null, callParams);

        return output;
    }

    public static void StaticMethod(Type classType, string methodName, object[] callParams)
    {
        var methodList = classType
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Static);

        if (methodList is null || !methodList.Any())
            throw new EntryPointNotFoundException();

        var method = methodList.First(x => x.Name == methodName && !x.IsPublic && x.GetParameters().Length == callParams.Length);

        var output = method.Invoke(null, callParams);
    }

    public static T? InstanceMethod<T>(object instance, string methodName, object[] callParams)
    {
        var classType = instance.GetType();
        var methodList = classType
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Instance);

        if (methodList is null || !methodList.Any())
            throw new EntryPointNotFoundException();

        var method = methodList.First(x => x.Name == methodName && !x.IsPublic && x.GetParameters().Length == callParams.Length);

        var output = (T?)method.Invoke(instance, callParams);

        return output;
    }
    public static void InstanceMethod(object instance, string methodName, object[]? callParams = null)
    {
        if (callParams is null)
        {
            callParams = Array.Empty<object>();
        }
        var classType = instance.GetType();
        var methodList = classType
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Instance);

        if (methodList is null || !methodList.Any())
            throw new EntryPointNotFoundException();

        var method = methodList.First(x => x.Name == methodName && !x.IsPublic && x.GetParameters().Length == callParams.Length);

        method.Invoke(instance, callParams);
    }

    public static void SetPrivate<T, TValue>(this T instance, Expression<Func<T, TValue>> propertyExpression, TValue value)
    {
        instance?
            .GetType()
            .GetProperty(GetName(propertyExpression))?
            .SetValue(instance, value, null);
    }

    private static string GetName<T, TValue>(Expression<Func<T, TValue>> exp)
    {
        if (exp.Body is not MemberExpression body)
        {
            var ubody = (UnaryExpression)exp.Body;
            body = (MemberExpression)ubody.Operand;
        }

        return body.Member.Name;
    }
}
